using System.Globalization;
using System.Text.RegularExpressions;

namespace Core.CPQ.WebPrices.Domain.PriceSearch;

/// <summary>
/// Содержит вспомогательные методы для разбора, агрегации и форматирования цен, найденных на веб-страницах.
/// </summary>
public static partial class PriceNormalizer
{
    /// <summary>
    /// Извлекает числовую цену из текста с пробелами, неразрывными пробелами, запятыми или точками.
    /// </summary>
    public static decimal? Parse(string? value)
    {
        if (string.IsNullOrWhiteSpace(value))
            return null;

        var match = NumericPriceRegex().Match(value.Replace('\u00a0', ' '));
        if (!match.Success)
            return null;

        var normalized = match.Value
            .Replace("\u00a0", "", StringComparison.Ordinal)
            .Replace(" ", "", StringComparison.Ordinal)
            .Replace(",", ".", StringComparison.Ordinal);

        return decimal.TryParse(
            normalized,
            NumberStyles.Number,
            CultureInfo.InvariantCulture,
            out var price)
            ? price
            : null;
    }

    /// <summary>
    /// Форматирует цену для вывода в Excel, используя запятую как десятичный разделитель.
    /// </summary>
    public static string Format(decimal value)
    {
        return value.ToString("0.##", CultureInfo.InvariantCulture)
            .Replace(".", ",", StringComparison.Ordinal);
    }

    [GeneratedRegex(@"(?:\d{1,3}(?:[\s\u00a0]\d{3})+|\d+)(?:[,.]\d{1,2})?", RegexOptions.Compiled)]
    private static partial Regex NumericPriceRegex();
}
