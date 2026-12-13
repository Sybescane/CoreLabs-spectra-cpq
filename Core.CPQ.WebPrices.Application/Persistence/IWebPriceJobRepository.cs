using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Application.Persistence;

/// <summary>
/// EF Core repository WebPrices: инкапсулирует выборки и сохранение агрегатов модуля.
/// </summary>
public interface IWebPriceJobRepository
{
    Task<WebPriceJob?> GetByIdAsync(Guid id, CancellationToken ct = default);

    Task<WebPriceJob?> GetByIdWithItemsAsync(Guid id, CancellationToken ct = default);

    Task<WebPriceJob?> GetByQueryResultIdWithItemsAsync(Guid queryResultId, CancellationToken ct = default);

    Task<IReadOnlyCollection<WebPriceJob>> ListByCompanyAsync(Guid companyId, CancellationToken ct = default);

    Task<WebPriceJobStatus?> GetStatusAsync(Guid id, CancellationToken ct = default);

    Task<IReadOnlyCollection<Guid>> ListFinalizableJobIdsAsync(CancellationToken ct = default);

    Task<WebPriceJob?> GetFinalizableByIdForUpdateAsync(
        Guid id,
        CancellationToken ct = default);

    Task<IReadOnlyCollection<WebPriceItemResult>> ListItemResultsAsync(
        Guid jobId,
        CancellationToken ct = default);

    Task AddAsync(WebPriceJob job, CancellationToken ct = default);

    void Update(WebPriceJob job);

    Task<bool> ExistsAsync(Guid id, CancellationToken ct = default);
}
