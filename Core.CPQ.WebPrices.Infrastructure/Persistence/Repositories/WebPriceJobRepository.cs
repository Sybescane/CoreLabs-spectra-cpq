using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Repositories;

/// <summary>
/// EF Core repository WebPrices: инкапсулирует выборки и сохранение агрегатов модуля.
/// </summary>
internal sealed class WebPriceJobRepository(WebPricesDbContext context) : IWebPriceJobRepository
{
    /// <summary>
    /// Загружает запись WebPrices по идентификатору.
    /// </summary>
    public Task<WebPriceJob?> GetByIdAsync(Guid id, CancellationToken ct = default)
    {
        return context.WebPriceJobs
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    /// <summary>
    /// Загружает WebPrices-задачу вместе со строками и кандидатами.
    /// </summary>
    public Task<WebPriceJob?> GetByIdWithItemsAsync(Guid id, CancellationToken ct = default)
    {
        return context.WebPriceJobs
            .Include(x => x.Items)
            .Include(x => x.QueryResults)
            .ThenInclude(x => x.Candidates)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.Id == id, ct);
    }

    /// <summary>
    /// Загружает WebPrices-задачу вместе со строками и результатами запросов по идентификатору результата запроса.
    /// </summary>
    public Task<WebPriceJob?> GetByQueryResultIdWithItemsAsync(Guid queryResultId, CancellationToken ct = default)
    {
        return context.WebPriceJobs
            .Include(x => x.Items)
            .Include(x => x.QueryResults)
            .ThenInclude(x => x.Candidates)
            .AsSplitQuery()
            .FirstOrDefaultAsync(x => x.QueryResults.Any(queryResult => queryResult.Id == queryResultId), ct);
    }

    /// <summary>
    /// Возвращает список by company.
    /// </summary>
    public async Task<IReadOnlyCollection<WebPriceJob>> ListByCompanyAsync(Guid companyId, CancellationToken ct = default)
    {
        return await context.WebPriceJobs
            .Include(x => x.Items)
            .AsNoTracking()
            .AsSplitQuery()
            .Where(x => x.CompanyId == companyId)
            .OrderByDescending(x => x.AuditInfo.CreatedAt)
            .ToArrayAsync(ct);
    }

    /// <summary>
    /// Возвращает status.
    /// </summary>
    public Task<WebPriceJobStatus?> GetStatusAsync(Guid id, CancellationToken ct = default)
    {
        return context.WebPriceJobs
            .AsNoTracking()
            .Where(x => x.Id == id)
            .Select(x => (WebPriceJobStatus?)x.Status)
            .FirstOrDefaultAsync(ct);
    }

    /// <summary>
    /// Возвращает задачи, у которых все строки достигли терминального статуса.
    /// </summary>
    public async Task<IReadOnlyCollection<Guid>> ListFinalizableJobIdsAsync(CancellationToken ct = default)
    {
        return await context.WebPriceJobs
            .FromSqlRaw("""
                SELECT *
                FROM web_price_jobs job
                WHERE job."Status" IN ('Queued', 'Running')
                  AND EXISTS (
                      SELECT 1
                      FROM web_price_job_items item
                      WHERE item."JobId" = job."Id")
                  AND NOT EXISTS (
                      SELECT 1
                      FROM web_price_job_items item
                      WHERE item."JobId" = job."Id"
                        AND item."Status" IN ('Pending', 'Processing', 'WaitingSearchResult'))
                  AND NOT EXISTS (
                      SELECT 1
                      FROM web_price_query_results query_result
                      WHERE query_result."JobId" = job."Id"
                        AND query_result."Status" IN ('Pending', 'Processing', 'WaitingSearchResult'))
                ORDER BY job."StartedAt" NULLS LAST, job."Id"
            """)
            .AsNoTracking()
            .Select(x => x.Id)
            .ToArrayAsync(ct);
    }

    /// <summary>
    /// Загружает финализируемую задачу под row-level lock, чтобы один worker сформировал результат.
    /// </summary>
    public Task<WebPriceJob?> GetFinalizableByIdForUpdateAsync(
        Guid id,
        CancellationToken ct = default)
    {
        return context.WebPriceJobs
            .FromSqlInterpolated($"""
                SELECT *
                FROM web_price_jobs job
                WHERE job."Status" IN ('Queued', 'Running')
                  AND job."Id" = {id}
                  AND EXISTS (
                      SELECT 1
                      FROM web_price_job_items item
                      WHERE item."JobId" = job."Id")
                  AND NOT EXISTS (
                      SELECT 1
                      FROM web_price_job_items item
                      WHERE item."JobId" = job."Id"
                        AND item."Status" IN ('Pending', 'Processing', 'WaitingSearchResult'))
                  AND NOT EXISTS (
                      SELECT 1
                      FROM web_price_query_results query_result
                      WHERE query_result."JobId" = job."Id"
                        AND query_result."Status" IN ('Pending', 'Processing', 'WaitingSearchResult'))
                FOR UPDATE SKIP LOCKED
                """)
            .Include(x => x.Items)
            .Include(x => x.QueryResults)
            .ThenInclude(x => x.Candidates)
            .AsSplitQuery()
            .FirstOrDefaultAsync(ct);
    }

    /// <summary>
    /// Возвращает проекцию строк и кандидатов для формирования итогового Excel.
    /// </summary>
    public async Task<IReadOnlyCollection<WebPriceItemResult>> ListItemResultsAsync(
        Guid jobId,
        CancellationToken ct = default)
    {
        return await context.WebPriceJobItems
            .AsNoTracking()
            .Join(
                context.WebPriceQueryResults.AsNoTracking(),
                item => item.QueryResultId,
                queryResult => queryResult.Id,
                (item, queryResult) => new { item, queryResult })
            .Where(x => x.item.JobId == jobId)
            .OrderBy(x => x.item.RowNumber)
            .Select(x => new WebPriceItemResult
            {
                RowNumber = x.item.RowNumber,
                ProductId = x.item.ProductId,
                Query = x.queryResult.Query,
                Status = x.item.Status,
                Error = x.item.Error,
                Candidates = x.queryResult.Candidates
                    .OrderByDescending(candidate => candidate.SourcePriority)
                    .ThenBy(candidate => candidate.UnitPrice)
                    .ThenBy(candidate => candidate.SourceDomain)
                    .ThenBy(candidate => candidate.SourceUrl)
                    .Select(candidate => new WebPriceCandidate
                    {
                        Query = x.queryResult.Query,
                        UnitPrice = candidate.UnitPrice,
                        Currency = candidate.Currency,
                        Unit = candidate.Unit,
                        SourcePrice = candidate.SourcePrice,
                        SourceCurrency = candidate.SourceCurrency,
                        SourceUnit = candidate.SourceUnit,
                        ConversionFactor = candidate.ConversionFactor,
                        SourceName = candidate.SourceName,
                        SourceDomain = candidate.SourceDomain,
                        SourceUrl = candidate.SourceUrl,
                        SearchTitle = candidate.SearchTitle,
                        ExtractedProductName = candidate.ExtractedProductName,
                        ExtractionMethod = candidate.ExtractionMethod,
                        SourcePriority = candidate.SourcePriority,
                        SourcePriorityReason = candidate.SourcePriorityReason
                    })
                    .ToArray()
            })
            .ToArrayAsync(ct);
    }

    /// <summary>
    /// Добавляет запись в хранилище WebPrices.
    /// </summary>
    public Task AddAsync(WebPriceJob job, CancellationToken ct = default)
    {
        return context.WebPriceJobs.AddAsync(job, ct).AsTask();
    }

    /// <summary>
    /// Помечает агрегат WebPrices как измененный в EF Core context.
    /// </summary>
    public void Update(WebPriceJob job)
    {
        context.WebPriceJobs.Update(job);
    }

    /// <summary>
    /// Проверяет существование записи WebPrices.
    /// </summary>
    public Task<bool> ExistsAsync(Guid id, CancellationToken ct = default)
    {
        return context.WebPriceJobs.AnyAsync(x => x.Id == id, ct);
    }
}
