using Core.CPQ.Auth.Domain.Entities;
using Core.CPQ.Auth.Domain.Repositories;
using Core.CPQ.Framework.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.Auth.Infrastructure.Persistence.Repositories;

public class SessionRepository(AuthDbContext context)
    : EfRepository<Session>(context), ISessionRepository
{
    public Task<Session?> ByRefreshTokenAsync(string refreshToken, CancellationToken ct = default)
    {
        return Set.FirstOrDefaultAsync(x => x.RefreshToken == refreshToken, ct);
    }

    public async Task RevokeByAccountIdAsync(Guid accountId, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        await Set
            .Where(x => x.AccountId == accountId && x.RevokedAt == null)
            .ExecuteUpdateAsync(x => x.SetProperty(session => session.RevokedAt, now), ct);
    }
}
