using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Application.PriceSearch.Providers;

/// <summary>
/// Провайдер внешней или доменной возможности WebPrices.
/// </summary>
public interface IDeferredWebSearchProvider
{
    Task<DeferredSearchSubmission> SubmitDeferredAsync(
        string query,
        int limit,
        CancellationToken ct = default);

    Task<DeferredSearchResult> GetDeferredResultAsync(
        string operationId,
        int limit,
        CancellationToken ct = default);
}

/// <summary>
/// Результат создания deferred search operation у внешнего провайдера.
/// </summary>
public sealed record DeferredSearchSubmission(string OperationId);

/// <summary>
/// Текущее состояние и ссылки, полученные из deferred search operation.
/// </summary>
public sealed record DeferredSearchResult(
    DeferredSearchResultStatus Status,
    IReadOnlyCollection<WebSearchLink> Links,
    string Error = "");

/// <summary>
/// Перечисление состояний или режимов WebPrices.
/// </summary>
public enum DeferredSearchResultStatus
{
    /// <summary>
    /// Задача выполняется.
    /// </summary>
    Running = 0,

    /// <summary>
    /// Задача завершена без ошибок строк.
    /// </summary>
    Completed = 1,

    /// <summary>
    /// Задача или операция завершилась ошибкой.
    /// </summary>
    Failed = 2
}
