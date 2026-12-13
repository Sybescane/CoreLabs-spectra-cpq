using System.ComponentModel.DataAnnotations;
using Core.CPQ.Auth.Contract.Dto.invitations;
using Core.CPQ.Auth.Contract.Services;
using Core.CPQ.Company.Contract.Enum;
using Core.CPQ.Company.Contract.Dto;
using Core.CPQ.Company.Contract.Exceptions;
using Core.CPQ.Company.Contract.Interfaces;
using CompanyEntity = Core.CPQ.Company.Domain.Entities.Company;
using Core.CPQ.Company.Domain.Repositories;
using Core.CPQ.Company.Mappers;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Context;
using Core.CPQ.Framework.Features;
using Core.CPQ.Framework.Persistence;
using Core.CPQ.OrganizationAccess.Contract.Dto.OrgStruct;
using Core.CPQ.OrganizationAccess.Contract.Dto.Role;
using Core.CPQ.OrganizationAccess.Contract.Permissions;
using Core.CPQ.OrganizationAccess.Contract.Services;

namespace Core.CPQ.Company.Services;

internal class CompanyServices(
    ICompanyRepository companyRepository,
    IInvitationService invitationService,
    IOrgStructService orgStructService,
    IRoleService roleService,
    ISystemFeatureCatalog featureCatalog,
    IFeatureStateCache featureStateCache,
    ICompanyUnitOfWork unitOfWork)
    : ICompanyServices
{
    private const string DefaultAdminRoleName = "Administrator";
    private const string DefaultRootDepartmentName = "Основное подразделение";

    public async Task<CompanyPaginationListDto> GetByPagedAsync(int numberPage = 1, int sizePage = 10, CancellationToken cancellationToken = default)
    {
        var countDocument = await companyRepository.CountAsync(cancellationToken);
        var countPages = (int)Math.Ceiling(countDocument / (double)sizePage);
        var companiesByPaged =
            await companyRepository.GetByPageAsync(numberPage, sizePage, ct: cancellationToken);
        var companies = companiesByPaged.Select(CompanyMapper.ToResponse).ToList();

        return new CompanyPaginationListDto
        {
            Companies = companies,
            PageCount = countPages,
        };
    }
    
    public async Task<Guid> CreateCompanyAsync(
        ActorContext actor,
        CreateCompanyDto dto,
        CancellationToken cancellationToken = default)
    {
        if (actor.IsSuperAdmin is false)
            throw new ForbiddenAccessException("Создать компанию может только суперадмин");

        if (string.IsNullOrEmpty(dto.Name))
            throw new ValidationException("Name should not be empty.");

        var existing = await companyRepository.GetByInnAsync(dto.Inn, cancellationToken);
        if (existing is not null)
            throw new InvalidDataException($"Company {dto.Inn} already exists.");

        var company = new CompanyEntity
        {
            Id = Guid.NewGuid(),
            Name = dto.Name,
            Inn = dto.Inn,
            Address = dto.Address,
            MaxWorkerCount = dto.MaxWorkerCount,
            Status = CompanyStatus.Active,
            TariffPlan = CompanyTariffPlan.Base,
            AuditInfo = new Audit
            {
                CreatedAt = DateTime.UtcNow,
                CreatedBy = actor.AccountId.ToString(),
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = actor.AccountId.ToString(),
            }
        };

        await companyRepository.AddAsync(company, cancellationToken);

        await using var tx = await unitOfWork.BeginTransactionAsync(cancellationToken);

        try
        {
            var companyId = company.Id;

            // создаем дефолтную роль (ADMIN)
            await EnsureAdminRoleAsync(companyId);

            // создаем дефолтный департамент
            await EnsureRootDepartmentAsync(companyId);

            await unitOfWork.SaveChangesAsync(cancellationToken);
            await tx.CommitAsync(cancellationToken);

            return companyId;
        }
        catch
        {
            await tx.RollbackAsync(cancellationToken);
            throw;
        }
    }

    public async Task<CompanyAdminInvitationResponse> InviteCompanyAdminAsync(
        ActorContext actor,
        Guid companyId,
        InviteCompanyAdminRequest request,
        CancellationToken cancellationToken = default)
    {
        if (actor.IsSuperAdmin is false)
            throw new ForbiddenAccessException("Пригласить администратора компании может только суперадмин");

        if (string.IsNullOrWhiteSpace(request.Email))
            throw new ValidationException("Email should not be empty.");

        var company = await companyRepository.GetByIdAsync(companyId, cancellationToken);
        if (company is null)
            throw new ArgumentException($"Company with id {companyId} not found");

        var roleId = request.RoleId ?? (await EnsureAdminRoleAsync(companyId)).Id;
        var departmentId = request.DepartmentId ?? await EnsureRootDepartmentAsync(companyId);

        var invitation = await invitationService.CreateInvitationAsync(actor, new CreateInvitationRequest
        {
            Email = request.Email,
            RoleId = roleId,
            DepartmentId = departmentId
        }, companyId, cancellationToken);

        return new CompanyAdminInvitationResponse
        {
            Id = invitation.Id,
            Email = invitation.Email,
            CreatedAt = invitation.CreatedAt,
            ExpiresAt = invitation.ExpiresAt,
            Status = invitation.Status.ToString(),
            RoleName = invitation.RoleName,
            DepartmentName = invitation.DepartmentName
        };
    }
    
    public async Task UpdateSystemFeatures(
        ActorContext actor,
        Guid companyId,
        string[] features,
        CancellationToken cancellationToken = default)
    {
        if (actor.IsSuperAdmin is false)
        {
            throw new CompanyAccessDeniedException(companyId.ToString());
        }

        var company = await companyRepository.GetByIdAsync(companyId, cancellationToken);

        if (company is null)
        {
            throw new Exception("Company not found");
        }

        var allowed = featureCatalog.GetAll().Select(f => f.Id).ToHashSet(StringComparer.Ordinal);

        if (features.Any(x => !allowed.Contains(x)))
        {
            throw new ValidationException("System features do not exist.");
        }

        company.SystemFeatures = features
            .Distinct(StringComparer.Ordinal)
            .ToList();

        companyRepository.Update(company);

        await unitOfWork.SaveChangesAsync(cancellationToken);
        featureStateCache.Invalidate(companyId);
    }
    
    public async Task ReplaceCompanyAsync(
        ActorContext actor,
        Guid id,
        CompanyUpdateRequest response,
        CancellationToken cancellationToken = default)
    {
        if (actor.IsSuperAdmin is false)
        {
            throw new CompanyAccessDeniedException(id.ToString());
        }

        var company = await companyRepository.GetByIdAsync(id, cancellationToken);

        if (company is null)
        {
            throw new ArgumentException($"Company with id {id} not found");
        }

        company.Name = response.Name;
        company.Inn = response.Inn;
        company.Address = response.Address;
        company.MaxWorkerCount = response.MaxWorkerCount;
        company.TariffPlan = response.TariffPlan;
        company.Status = response.Status;

        await unitOfWork.SaveChangesAsync(cancellationToken);
    }


    public async Task DeleteCompanyAsync(ActorContext actor, Guid companyId, CancellationToken cancellationToken = default)
    {
        if (actor.IsSuperAdmin is false)
        {
            throw new CompanyAccessDeniedException(companyId.ToString());
        }
        
        var company = await companyRepository.GetByIdAsync(companyId, cancellationToken);

        if (company is null)
        {
            throw new ArgumentException($"Company with id {companyId} not found");
        }

        companyRepository.Delete(company);
        
        await unitOfWork.SaveChangesAsync(cancellationToken);
    }
    
    public async Task<CompanyResponse> GetById(Guid id)
    {
        var companyDoc = await companyRepository.GetByIdAsync(id);

        if(companyDoc is null)
        {
            throw new ArgumentException($"Company with {id} not exists");
        }

        return CompanyMapper.ToResponse(companyDoc);
    }

    private async Task<RoleResponse> EnsureAdminRoleAsync(Guid companyId)
    {
        var company = new CompanyContext(companyId);
        var roles = await roleService.GetAllRolesAsync(company);
        var adminRole = roles.FirstOrDefault(x =>
            string.Equals(x.Name, DefaultAdminRoleName, StringComparison.OrdinalIgnoreCase));

        return adminRole ?? await roleService.CreateRoleAsync(new CreateRoleRequest
        {
            Name = DefaultAdminRoleName,
            Description = "Системная роль администратора",
            Permissions = PermissionList.GetAllPermissionIds().ToList()
        }, companyId);
    }

    private async Task<Guid> EnsureRootDepartmentAsync(Guid companyId)
    {
        var company = new CompanyContext(companyId);
        var departments = await orgStructService.GetTreeAsync(company);
        var rootDepartment = departments.FirstOrDefault(x =>
            x.ParentId is null
            && string.Equals(x.Name, DefaultRootDepartmentName, StringComparison.OrdinalIgnoreCase));

        return rootDepartment?.Id
               ?? await orgStructService.CreateAsync(companyId, new CreateOrgStructDto(DefaultRootDepartmentName, null));
    }
}
