using Core.CPQ.Auth.Domain.Entities;
using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.Auth.Domain.Repositories;

public interface IAccountRepository : IRepository<Account>
{
    Task<Account?> ByEmailAsync(string email, CancellationToken ct = default);
    Task<Account?> ByNormalizedEmailAsync(string normalizedEmail, CancellationToken ct = default);
}
