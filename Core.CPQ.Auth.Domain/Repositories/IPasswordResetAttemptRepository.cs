using Core.CPQ.Auth.Domain.Entities;
using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.Auth.Domain.Repositories;

public interface IPasswordResetAttemptRepository : IRepository<PasswordResetAttempt>
{
    Task<PasswordResetAttempt?> GetByTokenAsync(string token, CancellationToken ct = default);
}
