using Core.CPQ.Framework.Persistence;
using Core.CPQ.Support.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;

namespace Core.CPQ.Support.Infrastructure.Persistence;

internal sealed class SupportUnitOfWork(SupportDbContext dbContext) : ISupportUnitOfWork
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
        return new EfSupportUnitOfWorkTransaction(transaction);
    }

    private static bool IsUniqueViolation(DbUpdateException exception)
    {
        return exception.InnerException is PostgresException postgresException &&
               postgresException.SqlState == PostgresErrorCodes.UniqueViolation;
    }
}

internal sealed class EfSupportUnitOfWorkTransaction(IDbContextTransaction transaction) : IUnitOfWorkTransaction
{
    public Task CommitAsync(CancellationToken ct = default)
        => transaction.CommitAsync(ct);

    public Task RollbackAsync(CancellationToken ct = default)
        => transaction.RollbackAsync(ct);

    public ValueTask DisposeAsync()
        => transaction.DisposeAsync();
}
