namespace Core.CPQ.WebPrices.Application.PriceSearch;

/// <summary>
/// Приоритет источника найденной цены.
/// </summary>
public sealed record WebPriceSourcePriority(int Priority, string Reason)
{
    /// <summary>
    /// Отсутствие приоритета источника.
    /// </summary>
    public static WebPriceSourcePriority None { get; } = new(0, string.Empty);
}
