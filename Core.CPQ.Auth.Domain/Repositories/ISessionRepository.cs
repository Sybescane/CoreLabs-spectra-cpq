using Core.CPQ.Auth.Domain.Entities;
using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.Auth.Domain.Repositories;

public interface ISessionRepository : IRepository<Session>
{
    Task<Session?> ByRefreshTokenAsync(string refreshToken, CancellationToken ct = default);
    Task RevokeByAccountIdAsync(Guid accountId, CancellationToken ct = default);
}
