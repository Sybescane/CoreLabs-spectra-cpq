using Core.CPQ.Auth.Domain.Entities;
using Core.CPQ.Auth.Domain.Enums;
using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.Auth.Domain.Repositories;

public interface IExternalIdentityRepository : IRepository<ExternalIdentity>
{
    Task<ExternalIdentity?> ByProviderAsync(
        ExternalIdentityProviderType providerType,
        string providerUserId,
        CancellationToken ct = default);

    Task<ExternalIdentity?> ByAccountAndProviderAsync(
        Guid accountId,
        ExternalIdentityProviderType providerType,
        CancellationToken ct = default);

    Task<List<ExternalIdentity>> GetByAccountAsync(Guid accountId, CancellationToken ct = default);
}
