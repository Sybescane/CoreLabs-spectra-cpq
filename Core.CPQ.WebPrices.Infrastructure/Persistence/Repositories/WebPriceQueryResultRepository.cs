using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core repository WebPrices: инкапсулирует выборки и сохранение результатов уникальных запросов.
/// </summary>
internal sealed class WebPriceQueryResultRepository(WebPricesDbContext context)
    : IWebPriceQueryResultRepository
{
    /// <summary>
    /// Загружает результат уникального запроса по идентификатору.
    /// </summary>
    public Task<WebPriceQueryResult?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return context.WebPriceQueryResults
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    /// <summary>
    /// Загружает результат уникального запроса вместе с кандидатами.
    /// </summary>
    public Task<WebPriceQueryResult?> GetByIdWithCandidatesAsync(Guid id, CancellationToken ct = default)
    {
        return context.WebPriceQueryResults
            .Include(x => x.Candidates)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    /// <summary>
    /// Возвращает результаты уникальных запросов WebPrices-задачи.
    /// </summary>
    public async Task<IReadOnlyCollection<WebPriceQueryResult>> ListByJobIdAsync(
        Guid jobId,
        CancellationToken ct = default)
    {
        return await context.WebPriceQueryResults
            .Where(x => x.JobId == jobId)
            .OrderBy(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .ToArrayAsync(ct);
    }

    /// <summary>
    /// Возвращает deferred query results, готовые к опросу.
    /// </summary>
    public async Task<IReadOnlyCollection<Guid>> ListDueQueryResultIdsAsync(
        DateTime now,
        int take,
        CancellationToken ct = default)
    {
        if (take <= 0)
            return [];

        return await context.WebPriceQueryResults
            .AsNoTracking()
            .Where(x => x.Status == WebPriceItemStatus.WaitingSearchResult)
            .Where(x => x.NextPollAt != null && x.NextPollAt <= now)
            .Join(
                context.WebPriceJobs.Where(job =>
                    job.Status != WebPriceJobStatus.Completed
                    && job.Status != WebPriceJobStatus.CompletedWithErrors
                    && job.Status != WebPriceJobStatus.Failed
                    && job.Status != WebPriceJobStatus.Cancelled),
                queryResult => queryResult.JobId,
                job => job.Id,
                (queryResult, _) => queryResult)
            .OrderBy(x => x.NextPollAt)
            .ThenBy(x => x.CreatedAt)
            .ThenBy(x => x.Id)
            .Select(x => x.Id)
            .Take(take)
            .ToArrayAsync(ct);
    }

    /// <summary>
    /// Добавляет результат уникального запроса в хранилище WebPrices.
    /// </summary>
    public Task AddAsync(WebPriceQueryResult result, CancellationToken ct = default)
    {
        return context.WebPriceQueryResults.AddAsync(result, ct).AsTask();
    }

    /// <summary>
    /// Помечает результат уникального запроса как измененный в EF Core context.
    /// </summary>
    public void Update(WebPriceQueryResult queryResult)
    {
        context.WebPriceQueryResults.Update(queryResult);
    }
}
