namespace Core.CPQ.WebPrices.Domain.PriceSearch;

/// <summary>
/// Нормализует валюты и единицы измерения цен для сравнения и Excel-вывода.
/// </summary>
public static class PriceMeasurementNormalizer
{
    /// <summary>
    /// Выполняет операцию Normalize Currency.
    /// </summary>
    public static string NormalizeCurrency(string? value)
    {
        var normalized = (value ?? string.Empty).Trim().TrimEnd('.').ToUpperInvariant();
        return normalized switch
        {
            "" => "RUB",
            "₽" => "RUB",
            "Р" => "RUB",
            "РУБ" => "RUB",
            "RUR" => "RUB",
            _ => normalized
        };
    }

    /// <summary>
    /// Выполняет операцию Normalize Unit.
    /// </summary>
    public static string NormalizeUnit(string? value)
    {
        var normalized = (value ?? string.Empty)
            .Trim()
            .TrimEnd('.')
            .ToLowerInvariant();

        return normalized switch
        {
            "метр" or "метра" or "метров" => "м",
            "километр" or "километра" or "километров" => "км",
            "штука" or "штуки" or "штук" or "шт" => "шт",
            _ => normalized
        };
    }

    /// <summary>
    /// Приводит валюту к формату отображения в Excel.
    /// </summary>
    public static string FormatCurrency(string? value)
    {
        return NormalizeCurrency(value) switch
        {
            "RUB" => "руб",
            var currency => currency
        };
    }
}
