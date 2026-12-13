using System.Security.Cryptography;
using Core.CPQ.Auth.Contract.Dto.PasswordResets;
using Core.CPQ.Auth.Contract.Services;
using Core.CPQ.Auth.Domain.Entities;
using Core.CPQ.Auth.Domain.Enums;
using Core.CPQ.Auth.Domain.Repositories;
using Core.CPQ.Framework.Mail.Contracts;
using Core.CPQ.Framework.Mail.Models;
using Microsoft.AspNetCore.Identity;

namespace Core.CPQ.Auth.Services.PasswordReset;

internal class PasswordResetService(
    IAccountRepository accountRepository,
    IExternalIdentityRepository externalIdentityRepository,
    IPasswordResetAttemptRepository attemptRepository,
    ISessionRepository sessionRepository,
    IPasswordHasher<ExternalIdentity> passwordHasher,
    IMailService mailService,
    IPasswordResetEmailBuilder emailBuilder,
    IAuthUnitOfWork unitOfWork)
    : IPasswordResetService
{
    public async Task ForgotPasswordAsync(ForgotPasswordRequest request, CancellationToken ct = default)
    {
        var normalizedEmail = request.Email.ToUpperInvariant();
        var account = await accountRepository.ByNormalizedEmailAsync(normalizedEmail, ct);

        // В целях безопасности не выдаем ошибку, если email не найден.
        if (account is null || !account.IsActive)
            return;

        var externalIdentity = await externalIdentityRepository.ByProviderAsync(
            ExternalIdentityProviderType.Local,
            normalizedEmail,
            ct);

        if (externalIdentity is null
            || externalIdentity.AccountId != account.Id
            || !externalIdentity.IsActive
            || string.IsNullOrWhiteSpace(externalIdentity.PasswordHash))
        {
            return;
        }

        var resetToken = GenerateSecureToken();

        var resetDocument = new PasswordResetAttempt
        {
            AccountId = account.Id,
            Token = resetToken,
            ExpiresAt = DateTime.UtcNow.AddHours(2),
            IsUsed = false,
        };

        await attemptRepository.AddAsync(resetDocument, ct);
        await unitOfWork.SaveChangesAsync(ct);

        var mailData = new MailData(
            to: [account.Email],
            subject: emailBuilder.BuildSubject(),
            htmlBody: emailBuilder.BuildEmail(resetToken)
        );

        await mailService.SendAsync(mailData, ct);
    }

    public async Task ResetPasswordAsync(ResetPasswordRequest request, CancellationToken ct = default)
    {
        var resetDoc = await attemptRepository.GetByTokenAsync(request.Token, ct);

        if (resetDoc == null || resetDoc.IsUsed || resetDoc.ExpiresAt < DateTime.UtcNow)
        {
            throw new InvalidOperationException("Токен восстановления недействителен или его срок действия истек.");
        }

        var accountId = resetDoc.AccountId;
        var externalIdentity = await externalIdentityRepository.ByAccountAndProviderAsync(
            accountId,
            ExternalIdentityProviderType.Local,
            ct);

        if (externalIdentity is null || !externalIdentity.IsActive)
        {
            throw new InvalidOperationException("Локальная учетная запись не найдена.");
        }

        externalIdentity.PasswordHash = passwordHasher.HashPassword(externalIdentity, request.NewPassword);
        externalIdentityRepository.Update(externalIdentity);

        await sessionRepository.RevokeByAccountIdAsync(accountId, ct);

        resetDoc.IsUsed = true;
        attemptRepository.Update(resetDoc);

        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<bool> ValidateTokenAsync(string token, CancellationToken ct = default)
    {
        var resetDoc = await attemptRepository.GetByTokenAsync(token, ct);

        if (resetDoc == null || resetDoc.IsUsed || resetDoc.ExpiresAt < DateTime.UtcNow)
        {
            return false;
        }

        return true;
    }

    private static string GenerateSecureToken(int length = 32)
    {
        var bytes = RandomNumberGenerator.GetBytes(length);
        return Convert.ToBase64String(bytes)
            .Replace('+', '-')
            .Replace('/', '_')
            .TrimEnd('=');
    }
}
