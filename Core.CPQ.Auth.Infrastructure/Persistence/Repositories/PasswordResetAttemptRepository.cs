using Core.CPQ.Auth.Domain.Entities;
using Core.CPQ.Auth.Domain.Repositories;
using Core.CPQ.Framework.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.Auth.Infrastructure.Persistence.Repositories;

public class PasswordResetAttemptRepository(AuthDbContext context) : EfRepository<PasswordResetAttempt>(context), IPasswordResetAttemptRepository
{
    public Task<PasswordResetAttempt?> GetByTokenAsync(string token, CancellationToken ct = default)
    {
        return Set.FirstOrDefaultAsync(x => x.Token == token, cancellationToken: ct);
    }
}
