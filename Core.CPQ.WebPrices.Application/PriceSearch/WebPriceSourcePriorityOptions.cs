namespace Core.CPQ.WebPrices.Application.PriceSearch;

/// <summary>
/// Настройки поведения компонента WebPrices.
/// </summary>
public sealed class WebPriceSourcePriorityOptions
{
    /// <summary>
    /// Правила приоритизации источников цен.
    /// </summary>
    public List<WebPriceSourcePriorityRule> Rules { get; init; } =
    [
        new WebPriceSourcePriorityRule
        {
            Domain = "etm.ru",
            Priority = 100,
            Reason = "Приоритетный источник: etm.ru"
        }
    ];
}

/// <summary>
/// Одно правило приоритизации источника цены по домену.
/// </summary>
public sealed class WebPriceSourcePriorityRule
{
    /// <summary>
    /// Домен источника, к которому применяется правило.
    /// </summary>
    public string Domain { get; init; } = string.Empty;

    /// <summary>
    /// Числовой приоритет источника.
    /// </summary>
    public int Priority { get; init; }

    /// <summary>
    /// Человекочитаемое объяснение правила или результата.
    /// </summary>
    public string Reason { get; init; } = string.Empty;
}
