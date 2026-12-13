using Core.CPQ.Auth.Domain.Repositories;
using Core.CPQ.Framework.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;

namespace Core.CPQ.Auth.Infrastructure.Persistence;

internal class AuthUnitOfWork(AuthDbContext dbContext) : IAuthUnitOfWork
{
    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            return await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateException ex) when (IsUniqueViolation(ex))
        {
            var postgresException = (PostgresException)ex.InnerException!;

            throw new UniqueConstraintViolationException(postgresException.ConstraintName, ex);
        }
    }

    public async Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken ct = default)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync(ct);
        return new EfAuthUnitOfWorkTransaction(transaction);
    }

    private static bool IsUniqueViolation(DbUpdateException exception)
    {
        return exception.InnerException is PostgresException postgresException &&
               postgresException.SqlState == PostgresErrorCodes.UniqueViolation;
    }
}

internal sealed class EfAuthUnitOfWorkTransaction(IDbContextTransaction transaction) : IUnitOfWorkTransaction
{
    public Task CommitAsync(CancellationToken ct = default)
        => transaction.CommitAsync(ct);

    public Task RollbackAsync(CancellationToken ct = default)
        => transaction.RollbackAsync(ct);

    public ValueTask DisposeAsync()
        => transaction.DisposeAsync();
}
