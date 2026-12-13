using Core.CPQ.Framework.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Storage;
using Npgsql;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence;

internal class ProductConfiguratorUnitOfWork(ProductConfiguratorDbContext dbContext)
    : IProductConfiguratorUnitOfWork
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
        return new EfUnitOfWorkTransaction(transaction);
    }

    private static bool IsUniqueViolation(DbUpdateException exception)
    {
        return exception.InnerException is PostgresException postgresException &&
               postgresException.SqlState == PostgresErrorCodes.UniqueViolation;
    }
}

internal sealed class EfUnitOfWorkTransaction(IDbContextTransaction transaction) : IUnitOfWorkTransaction
{
    public Task CommitAsync(CancellationToken ct = default)
        => transaction.CommitAsync(ct);

    public Task RollbackAsync(CancellationToken ct = default)
        => transaction.RollbackAsync(ct);

    public ValueTask DisposeAsync()
        => transaction.DisposeAsync();
}
