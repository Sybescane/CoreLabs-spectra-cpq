using Core.CPQ.WebPrices.Domain.Jobs;

namespace Core.CPQ.WebPrices.Application.Persistence;

/// <summary>
/// EF Core repository WebPrices: инкапсулирует выборки и сохранение результатов уникальных запросов.
/// </summary>
public interface IWebPriceQueryResultRepository
{
    Task<WebPriceQueryResult?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<WebPriceQueryResult?> GetByIdWithCandidatesAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyCollection<WebPriceQueryResult>> ListByJobIdAsync(Guid jobId, CancellationToken ct = default);

    Task<IReadOnlyCollection<Guid>> ListDueQueryResultIdsAsync(
        DateTime now,
        int take,
        CancellationToken ct = default);

    Task AddAsync(WebPriceQueryResult result, CancellationToken ct = default);

    void Update(WebPriceQueryResult queryResult);
}
