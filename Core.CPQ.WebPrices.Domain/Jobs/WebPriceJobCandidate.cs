using Core.CPQ.Framework.Common;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Domain.Jobs;

/// <summary>
/// Представляет найденный вариант цены для одной позиции задачи.
/// </summary>
public sealed class WebPriceJobCandidate : DomainEntity
{
    private WebPriceJobCandidate()
    {
    }

    /// <summary>
    /// Идентификатор результата уникального запроса, для которого найден кандидат.
    /// </summary>
    public Guid QueryResultId { get; private set; }

    /// <summary>
    /// Цена, приведенная к нормализованной единице измерения.
    /// </summary>
    public decimal UnitPrice { get; private set; }

    /// <summary>
    /// Код валюты нормализованной цены.
    /// </summary>
    public string Currency { get; private set; } = "RUB";

    /// <summary>
    /// Нормализованная единица измерения цены.
    /// </summary>
    public string Unit { get; private set; } = string.Empty;

    /// <summary>
    /// Цена в том виде, в котором она была найдена на странице.
    /// </summary>
    public decimal SourcePrice { get; private set; }

    /// <summary>
    /// Код валюты цены, найденной на странице.
    /// </summary>
    public string SourceCurrency { get; private set; } = "RUB";

    /// <summary>
    /// Единица измерения цены, найденной на странице.
    /// </summary>
    public string SourceUnit { get; private set; } = string.Empty;

    /// <summary>
    /// Коэффициент, примененный к исходной цене для получения нормализованной цены.
    /// </summary>
    public decimal? ConversionFactor { get; private set; }

    /// <summary>
    /// Человекочитаемое название источника цены.
    /// </summary>
    public string SourceName { get; private set; } = string.Empty;

    /// <summary>
    /// Домен страницы-источника.
    /// </summary>
    public string SourceDomain { get; private set; } = string.Empty;

    /// <summary>
    /// URL страницы, на которой была найдена цена.
    /// </summary>
    public string SourceUrl { get; private set; } = string.Empty;

    /// <summary>
    /// Заголовок, который поисковый провайдер вернул для URL источника.
    /// </summary>
    public string SearchTitle { get; private set; } = string.Empty;

    /// <summary>
    /// Название товара, извлеченное со страницы-источника.
    /// </summary>
    public string ExtractedProductName { get; private set; } = string.Empty;

    /// <summary>
    /// Способ парсинга, которым была получена цена.
    /// </summary>
    public PriceExtractionMethod ExtractionMethod { get; private set; }

    /// <summary>
    /// Приоритет источника цены. Чем больше значение, тем предпочтительнее кандидат.
    /// </summary>
    public int SourcePriority { get; private set; }

    /// <summary>
    /// Причина назначения приоритета источника.
    /// </summary>
    public string SourcePriorityReason { get; private set; } = string.Empty;

    /// <summary>
    /// Создает найденного кандидата цены для позиции задачи.
    /// </summary>
    public static WebPriceJobCandidate Create(
        Guid queryResultId,
        decimal unitPrice,
        string sourceName,
        string sourceDomain,
        string sourceUrl,
        string searchTitle,
        string extractedProductName,
        PriceExtractionMethod extractionMethod,
        string currency = "RUB",
        string unit = "",
        decimal? sourcePrice = null,
        string sourceCurrency = "",
        string sourceUnit = "",
        decimal? conversionFactor = null,
        int sourcePriority = 0,
        string sourcePriorityReason = "")
    {
        if (queryResultId == Guid.Empty)
            throw new DomainException("QueryResultId is required.");

        if (unitPrice <= 0)
            throw new DomainException("Unit price must be greater than zero.");

        if (string.IsNullOrWhiteSpace(sourceUrl))
            throw new DomainException("Source url is required.");

        var normalizedCurrency = PriceMeasurementNormalizer.NormalizeCurrency(currency);
        var normalizedUnit = PriceMeasurementNormalizer.NormalizeUnit(unit);
        var normalizedSourceCurrency = string.IsNullOrWhiteSpace(sourceCurrency)
            ? normalizedCurrency
            : PriceMeasurementNormalizer.NormalizeCurrency(sourceCurrency);
        var normalizedSourceUnit = string.IsNullOrWhiteSpace(sourceUnit)
            ? normalizedUnit
            : PriceMeasurementNormalizer.NormalizeUnit(sourceUnit);

        return new WebPriceJobCandidate
        {
            Id = Guid.NewGuid(),
            QueryResultId = queryResultId,
            UnitPrice = unitPrice,
            Currency = normalizedCurrency,
            Unit = normalizedUnit,
            SourcePrice = sourcePrice ?? unitPrice,
            SourceCurrency = normalizedSourceCurrency,
            SourceUnit = normalizedSourceUnit,
            ConversionFactor = conversionFactor,
            SourceName = sourceName,
            SourceDomain = sourceDomain,
            SourceUrl = sourceUrl,
            SearchTitle = searchTitle,
            ExtractedProductName = extractedProductName,
            ExtractionMethod = extractionMethod,
            SourcePriority = sourcePriority,
            SourcePriorityReason = sourcePriorityReason
        };
    }
}
