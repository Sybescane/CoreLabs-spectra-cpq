using Core.CPQ.Auth.Domain.Entities;
using Core.CPQ.Auth.Domain.Enums;
using Core.CPQ.Auth.Domain.Repositories;
using Core.CPQ.Framework.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.Auth.Infrastructure.Persistence.Repositories;

public sealed class ExternalIdentityRepository(AuthDbContext context)
    : EfRepository<ExternalIdentity>(context), IExternalIdentityRepository
{
    public Task<ExternalIdentity?> ByProviderAsync(
        ExternalIdentityProviderType providerType,
        string providerUserId,
        CancellationToken ct = default)
    {
        return Set.FirstOrDefaultAsync(
            x => x.ProviderType == providerType && x.ProviderUserId == providerUserId,
            ct);
    }

    public Task<List<ExternalIdentity>> GetByAccountAsync(Guid accountId, CancellationToken ct = default)
    {
        return Set
            .Where(x => x.AccountId == accountId)
            .ToListAsync(ct);
    }

    public Task<ExternalIdentity?> ByAccountAndProviderAsync(
        Guid accountId,
        ExternalIdentityProviderType providerType,
        CancellationToken ct = default)
    {
        return Set.FirstOrDefaultAsync(
            x => x.AccountId == accountId && x.ProviderType == providerType,
            ct);
    }
}
