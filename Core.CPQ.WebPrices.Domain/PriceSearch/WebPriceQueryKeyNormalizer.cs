using System.Text;
using System.Text.RegularExpressions;

namespace Core.CPQ.WebPrices.Domain.PriceSearch;

/// <summary>
/// Нормализует поисковый запрос в стабильный ключ для дедупликации строк внутри одной WebPrices-задачи.
/// </summary>
public interface IWebPriceQueryKeyNormalizer
{
    /// <summary>
    /// Возвращает нормализованный ключ запроса.
    /// </summary>
    string Normalize(string query);
}

/// <summary>
/// Нормализует поисковый запрос в стабильный ключ для дедупликации строк внутри одной WebPrices-задачи.
/// </summary>
public sealed partial class WebPriceQueryKeyNormalizer : IWebPriceQueryKeyNormalizer
{
    /// <summary>
    /// Дефолтная реализация для доменных фабрик, где DI недоступен.
    /// </summary>
    public static WebPriceQueryKeyNormalizer Instance { get; } = new();

    /// <summary>
    /// Возвращает безопасно нормализованный ключ запроса без агрессивного склеивания похожих, но разных товаров.
    /// </summary>
    public string Normalize(string query)
    {
        if (string.IsNullOrWhiteSpace(query))
            return string.Empty;

        var normalized = query
            .Normalize(NormalizationForm.FormKC)
            .Trim()
            .Replace('ё', 'е')
            .Replace('Ё', 'е')
            .ToLowerInvariant();

        return WhitespaceRegex().Replace(normalized, " ");
    }

    [GeneratedRegex(@"\s+", RegexOptions.CultureInvariant)]
    private static partial Regex WhitespaceRegex();
}
