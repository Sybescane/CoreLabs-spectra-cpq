using Core.CPQ.Auth.Contract.Dto.invitations;
using Core.CPQ.Auth.Contract.Services;
using Core.CPQ.Auth.Domain.Enums;
using ContractInvitationStatus = Core.CPQ.Auth.Contract.Enums.InvitationStatus;
using Core.CPQ.Auth.Domain.Entities;
using Core.CPQ.Auth.Domain.Repositories;
using DomainInvitationStatus = Core.CPQ.Auth.Domain.Enums.InvitationStatus;
using Core.CPQ.Company.Contract.Queries;
using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.Framework.Mail.Contracts;
using Core.CPQ.Framework.Mail.Models;
using Core.CPQ.Framework.Persistence;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Microsoft.AspNetCore.Identity;

namespace Core.CPQ.Auth.Services;

internal class InvitationService(
    IInvitationRepository invitationRepository,
    IAccountRepository accountRepository,
    IExternalIdentityRepository externalIdentityRepository,
    IAuthUnitOfWork unitOfWork,
    IMembershipService membershipService,
    IRoleService roleService,
    IOrgStructService orgStructService,
    IMailService mailService,
    IInvitationEmailBuilder emailBuilder,
    IDispatcher dispatcher,
    IPasswordHasher<ExternalIdentity> externalIdentityPasswordHasher)
    : IInvitationService
{
    public async Task<InvitationResponse> CreateInvitationAsync(
        RequestContext context,
        CreateInvitationRequest request,
        CancellationToken cancellationToken = default)
    {
        return await CreateInvitationInternalAsync(context.Actor, request, context.CompanyId, cancellationToken);
    }

    public async Task<InvitationResponse> CreateInvitationAsync(
        ActorContext actor,
        CreateInvitationRequest request,
        Guid companyId,
        CancellationToken cancellationToken = default)
    {
        return await CreateInvitationInternalAsync(actor, request, companyId, cancellationToken);
    }
    
    private async Task<InvitationResponse> CreateInvitationInternalAsync(
        ActorContext actor,
        CreateInvitationRequest request,
        Guid companyId,
        CancellationToken cancellationToken)
    {
        var role = await roleService.GetRoleByIdAndCompanyAsync(request.RoleId, companyId);

        var company = await dispatcher.Query(new GetCompanyByIdQuery(companyId), cancellationToken);
        if (company is null)
            throw new NotFoundException("Компания не найдена");

        var currentUsersCompany = await membershipService.CountActiveByCompanyAsync(companyId, cancellationToken);

        var now = DateTime.UtcNow;
        var currentPendingInvitations = await invitationRepository.CountAsync(
            x => x.CompanyId == companyId
                 && x.Status == DomainInvitationStatus.Pending
                 && !x.Used
                 && x.ExpiresAt > now,
            cancellationToken);

        if (currentUsersCompany >= company.MaxWorkerCount)
            throw new ForbiddenAccessException("Достигнут лимит пользователей в компании");

        if (currentUsersCompany + currentPendingInvitations >= company.MaxWorkerCount)
            throw new ForbiddenAccessException("Свободные места заняты отправленными приглашениями");

        if (role == null)
            throw new InvalidOperationException("Роль не найдена");

        var department = await orgStructService.GetById(request.DepartmentId);
        if (department is null)
            throw new InvalidOperationException("Департамент не найден");

        var normalizedEmail = NormalizeEmail(request.Email);
        var email = normalizedEmail.ToLowerInvariant();
        var account = await accountRepository.ByNormalizedEmailAsync(normalizedEmail, cancellationToken);

        if (account is not null)
        {
            var existingMembership = await membershipService.GetByAccountAndCompanyAsync(
                account.Id,
                companyId,
                cancellationToken);

            if (existingMembership is not null)
                throw new InvalidOperationException("Пользователь с таким email уже состоит в компании");
        }

        var existingPendingInvitation = await invitationRepository.GetPendingByEmailAsync(
            companyId,
            email,
            cancellationToken);

        if (existingPendingInvitation is not null)
            throw new InvalidOperationException("Для этого email уже есть активное приглашение");

        var token = Guid.NewGuid().ToString("N");
        var expiresAt = DateTime.UtcNow.AddDays(2);

        var invitation = new Invitation
        {
            Id = Guid.NewGuid(),
            Email = email,
            Token = token,
            ExpiresAt = expiresAt,
            CompanyId = companyId,
            RoleId = request.RoleId,
            RoleName = role.Name,
            DepartmentId = request.DepartmentId,
            DepartmentName = department.Name,
            InvitedAccountId = account?.Id,
            Used = false,
            Status = DomainInvitationStatus.Pending,
            AuditInfo = new Audit
            {
                CreatedAt = DateTime.UtcNow,
                CreatedBy = actor.AccountId.ToString(),
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = actor.AccountId.ToString(),
            }
        };

        await invitationRepository.AddAsync(invitation, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        await SendInvitationEmail(request.Email, token);

        return MapToInvitationResponse(invitation);
    }

    public async Task<ValidateInvitationResponse> ValidateTokenAsync(string token)
    {
        var invitation = await invitationRepository.GetValidByTokenAsync(token);
        var accountExists = false;

        if (invitation is not null)
        {
            accountExists = invitation.InvitedAccountId.HasValue
                            || await accountRepository.ByNormalizedEmailAsync(NormalizeEmail(invitation.Email)) is not null;
        }

        var isValid = invitation is { Used: false } && invitation.ExpiresAt > DateTime.UtcNow;
        return new ValidateInvitationResponse
        {
            IsValid = isValid,
            Email = invitation?.Email,
            CompanyId = invitation?.CompanyId,
            RoleId = invitation?.RoleId,
            DepartmentId = invitation?.DepartmentId,
            AccountExists = accountExists,
            RequiresPassword = isValid && !accountExists
        };
    }

    public async Task AcceptInvitationAsync(AcceptInvitationRequest request, CancellationToken cancellationToken)
    {
        var invitation = await invitationRepository.GetValidByTokenAsync(request.Token, cancellationToken);

        if (invitation == null)
            throw new InvalidOperationException("Приглашение не найдено или истекло");

        if (invitation.Used)
            throw new InvalidOperationException("Приглашение уже было использовано");

        var normalizedEmail = NormalizeEmail(invitation.Email);
        var account = invitation.InvitedAccountId.HasValue
            ? await accountRepository.GetByIdAsync(invitation.InvitedAccountId.Value, cancellationToken)
            : null;
        account ??= await accountRepository.ByNormalizedEmailAsync(normalizedEmail, cancellationToken);

        if (account is null)
        {
            if (string.IsNullOrWhiteSpace(request.Password))
                throw new InvalidOperationException("Пароль обязателен для нового аккаунта");

            account = await CreateAccountAsync(
                Guid.NewGuid(),
                invitation.Email,
                request.Fio,
                request.Password,
                request.Phone,
                cancellationToken);
        }
        else
        {
            account.Phone = NormalizePhone(request.Phone) ?? account.Phone;
            accountRepository.Update(account);
            await EnsureLocalExternalIdentityAsync(account, request.Password, cancellationToken);
        }

        await membershipService.CreateFromInvitationAsync(
            account.Id,
            invitation.CompanyId,
            invitation.RoleId,
            invitation.DepartmentId,
            request.Position,
            cancellationToken);

        invitation.Used = true;
        invitation.Status = DomainInvitationStatus.Accepted;
        invitation.InvitedAccountId = account.Id;
        invitationRepository.Update(invitation);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<List<InvitationResponse>> GetInvitationsAsync(CompanyContext company)
    {
        var invitations = await invitationRepository.GetByCompanyAsync(company.CompanyId);

        return invitations
            .Select(MapToInvitationResponse)
            .OrderByDescending(x => x.CreatedAt)
            .ToList();
    }

    public async Task RevokeInvitationAsync(CompanyContext company, Guid id, CancellationToken cancellationToken = default)
    {
        var invitation = await invitationRepository.GetByIdAsync(id, company.CompanyId, cancellationToken);
        if (invitation == null)
        {
            throw new InvalidOperationException("Приглашение не найдено");
        }

        invitation.Status = DomainInvitationStatus.Revoked;
        invitationRepository.Update(invitation);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    public async Task<InvitationResponse> ResendInvitationAsync(
        CompanyContext company,
        Guid id,
        CancellationToken cancellationToken = default)
    {
        var invitation = await invitationRepository.GetByIdAsync(id, company.CompanyId, cancellationToken);
        if (invitation == null)
            throw new InvalidOperationException("Приглашение не найдено");

        if (invitation.Used || invitation.Status == DomainInvitationStatus.Accepted)
            throw new InvalidOperationException("Принятое приглашение нельзя отправить повторно");

        if (invitation.Status == DomainInvitationStatus.Revoked)
            throw new InvalidOperationException("Отозванное приглашение нельзя отправить повторно");

        invitation.Token = Guid.NewGuid().ToString("N");
        invitation.ExpiresAt = DateTime.UtcNow.AddDays(2);
        invitation.Status = DomainInvitationStatus.Pending;
        invitation.Used = false;

        invitationRepository.Update(invitation);
        await unitOfWork.SaveChangesAsync(cancellationToken);
        await SendInvitationEmail(invitation.Email, invitation.Token);

        return MapToInvitationResponse(invitation);
    }

    #region Private Methods

    private async Task<Account> CreateAccountAsync(
        Guid accountId,
        string email,
        string fio,
        string password,
        string? phone,
        CancellationToken cancellationToken)
    {
        var normalizedEmail = NormalizeEmail(email);
        var account = new Account
        {
            Id = accountId,
            Email = normalizedEmail.ToLowerInvariant(),
            NormalizedEmail = normalizedEmail,
            Fio = fio.Trim(),
            Phone = NormalizePhone(phone),
            IsActive = true,
            IsPlatformAdmin = false,
            CreatedAt = DateTime.UtcNow
        };

        await accountRepository.AddAsync(account, cancellationToken);
        await CreateLocalExternalIdentityAsync(account.Id, normalizedEmail, password, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);

        return account;
    }

    private async Task EnsureLocalExternalIdentityAsync(
        Account account,
        string? password,
        CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(password))
            return;

        var normalizedEmail = NormalizeEmail(account.Email);
        var existingLocalIdentity = await externalIdentityRepository.ByProviderAsync(
            ExternalIdentityProviderType.Local,
            normalizedEmail,
            cancellationToken);

        if (existingLocalIdentity is not null)
            return;

        await CreateLocalExternalIdentityAsync(account.Id, normalizedEmail, password, cancellationToken);
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }

    private async Task CreateLocalExternalIdentityAsync(
        Guid accountId,
        string normalizedEmail,
        string password,
        CancellationToken cancellationToken)
    {
        var externalIdentity = new ExternalIdentity
        {
            Id = Guid.NewGuid(),
            AccountId = accountId,
            ProviderType = ExternalIdentityProviderType.Local,
            ProviderUserId = normalizedEmail,
            IsActive = true,
            CreatedAt = DateTime.UtcNow
        };

        externalIdentity.PasswordHash = externalIdentityPasswordHasher.HashPassword(externalIdentity, password);
        await externalIdentityRepository.AddAsync(externalIdentity, cancellationToken);
    }

    private async Task SendInvitationEmail(string email, string token)
    {
        var subject = emailBuilder.BuildInvitationSubject();
        var body = emailBuilder.BuildInvitationEmail(token, email);

        var mailData = new MailData(
            to: [email],
            subject: subject,
            htmlBody: body
        );

        await mailService.SendAsync(mailData);
    }

    private static InvitationResponse MapToInvitationResponse(Invitation invitation)
    {
        return new InvitationResponse
        {
            Id = invitation.Id,
            Email = invitation.Email,
            CreatedAt = invitation.AuditInfo.CreatedAt,
            ExpiresAt = invitation.ExpiresAt,
            Status = ResolveStatus(invitation),
            RoleName = invitation.RoleName,
            DepartmentName = invitation.DepartmentName
        };
    }

    private static ContractInvitationStatus ResolveStatus(Invitation invitation)
    {
        if (invitation.Status == DomainInvitationStatus.Revoked)
            return ContractInvitationStatus.Revoked;

        if (invitation.Status == DomainInvitationStatus.Accepted)
            return ContractInvitationStatus.Accepted;

        if (invitation.ExpiresAt <= DateTime.UtcNow)
            return ContractInvitationStatus.Expired;

        return ContractInvitationStatus.Pending;
    }

    private static string NormalizeEmail(string email)
    {
        return email.Trim().ToUpperInvariant();
    }

    private static string? NormalizePhone(string? phone)
    {
        return string.IsNullOrWhiteSpace(phone)
            ? null
            : phone.Trim();
    }

    #endregion
}
