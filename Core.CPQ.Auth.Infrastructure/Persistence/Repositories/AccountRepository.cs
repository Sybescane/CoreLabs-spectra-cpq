using Core.CPQ.Auth.Domain.Entities;
using Core.CPQ.Auth.Domain.Repositories;
using Core.CPQ.Framework.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.Auth.Infrastructure.Persistence.Repositories;

public sealed class AccountRepository(AuthDbContext context)
    : EfRepository<Account>(context), IAccountRepository
{
    public Task<Account?> ByEmailAsync(string email, CancellationToken ct = default)
    {
        return Set.FirstOrDefaultAsync(x => x.Email == email, ct);
    }

    public Task<Account?> ByNormalizedEmailAsync(string normalizedEmail, CancellationToken ct = default)
    {
        return Set.FirstOrDefaultAsync(x => x.NormalizedEmail == normalizedEmail, ct);
    }
}
