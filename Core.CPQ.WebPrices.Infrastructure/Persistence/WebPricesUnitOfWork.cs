using Core.CPQ.Framework.Persistence;
using Core.CPQ.WebPrices.Application.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;
using Microsoft.EntityFrameworkCore.Storage;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.WebPrices.Infrastructure.Persistence;

/// <summary>
/// Unit of Work для транзакционного сохранения изменений WebPrices.
/// </summary>
internal sealed class WebPricesUnitOfWork(
    WebPricesDbContext dbContext,
    ILogger<WebPricesUnitOfWork> logger)
    : IWebPricesUnitOfWork
{
    /// <summary>
    /// Сохраняет изменения WebPrices DbContext.
    /// </summary>
    public async Task<int> SaveChangesAsync(CancellationToken ct = default)
    {
        try
        {
            return await dbContext.SaveChangesAsync(ct);
        }
        catch (DbUpdateConcurrencyException ex)
        {
            await LogConcurrencyExceptionAsync(ex, ct);
            throw;
        }
    }

    /// <summary>
    /// Открывает транзакцию WebPrices Unit of Work.
    /// </summary>
    public async Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken ct = default)
    {
        var transaction = await dbContext.Database.BeginTransactionAsync(ct);
        return new EfWebPricesUnitOfWorkTransaction(transaction);
    }

    private async Task LogConcurrencyExceptionAsync(
        DbUpdateConcurrencyException exception,
        CancellationToken ct)
    {
        var trackedChanges = dbContext.ChangeTracker
            .Entries()
            .Where(x => x.State is not EntityState.Unchanged and not EntityState.Detached)
            .Select(x => new
            {
                Entity = x.Metadata.ClrType.Name,
                x.State,
                Keys = GetKeys(x),
                Values = GetValues(x.CurrentValues)
            })
            .ToArray();

        foreach (var entry in exception.Entries)
        {
            PropertyValues? databaseValues = null;
            string? databaseReadError = null;

            try
            {
                databaseValues = await entry.GetDatabaseValuesAsync(ct);
            }
            catch (Exception ex) when (ex is not OperationCanceledException)
            {
                databaseReadError = ex.Message;
            }

            logger.LogError(
                exception,
                "WebPrices concurrency conflict during SaveChanges. Entity={Entity}, State={State}, Keys={Keys}, OriginalValues={OriginalValues}, CurrentValues={CurrentValues}, DatabaseExists={DatabaseExists}, DatabaseValues={DatabaseValues}, DatabaseReadError={DatabaseReadError}, TrackedChanges={TrackedChanges}",
                entry.Metadata.ClrType.Name,
                entry.State,
                GetKeys(entry),
                GetValues(entry.OriginalValues),
                GetValues(entry.CurrentValues),
                databaseValues is not null,
                databaseValues is null ? null : GetValues(databaseValues),
                databaseReadError,
                trackedChanges);
        }
    }

    private static IReadOnlyDictionary<string, object?> GetKeys(EntityEntry entry)
    {
        var key = entry.Metadata.FindPrimaryKey();
        if (key is null)
            return new Dictionary<string, object?>();

        return key.Properties.ToDictionary(
            property => property.Name,
            property => entry.Property(property.Name).CurrentValue);
    }

    private static IReadOnlyDictionary<string, object?> GetValues(PropertyValues values)
    {
        return values.Properties.ToDictionary(
            property => property.Name,
            property => values[property]);
    }
}

/// <summary>
/// Unit of Work для транзакционного сохранения изменений WebPrices.
/// </summary>
internal sealed class EfWebPricesUnitOfWorkTransaction(IDbContextTransaction transaction) : IUnitOfWorkTransaction
{
    /// <summary>
    /// Фиксирует транзакцию WebPrices Unit of Work.
    /// </summary>
    public Task CommitAsync(CancellationToken ct = default)
    {
        return transaction.CommitAsync(ct);
    }

    /// <summary>
    /// Откатывает транзакцию WebPrices Unit of Work.
    /// </summary>
    public Task RollbackAsync(CancellationToken ct = default)
    {
        return transaction.RollbackAsync(ct);
    }

    /// <summary>
    /// Освобождает транзакционный ресурс Unit of Work.
    /// </summary>
    public ValueTask DisposeAsync()
    {
        return transaction.DisposeAsync();
    }
}
