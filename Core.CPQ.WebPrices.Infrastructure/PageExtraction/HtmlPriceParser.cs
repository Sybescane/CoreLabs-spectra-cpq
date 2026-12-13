using System.Net;
using System.Text.Json;
using System.Text.RegularExpressions;
using Core.CPQ.WebPrices.Application.PriceSearch.Providers;
using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Infrastructure.PageExtraction;

/// <summary>
/// Парсер данных, используемый WebPrices при поиске или извлечении цен.
/// </summary>
internal static partial class HtmlPriceParser
{
    /// <summary>
    /// Разбирает HTML страницы и извлекает признаки цены.
    /// </summary>
    public static WebPagePriceExtractionResult Parse(string html)
    {
        if (string.IsNullOrWhiteSpace(html))
            return new WebPagePriceExtractionResult(string.Empty, null, PriceExtractionMethod.Unknown);

        var name = ExtractJsonLdName(html);
        var price = ExtractJsonLdPrice(html);
        if (price is not null)
        {
            return new WebPagePriceExtractionResult(
                name,
                price.Amount,
                PriceExtractionMethod.JsonLd,
                WebPagePriceAvailability.NumericPrice,
                price.Currency,
                price.Unit);
        }

        name = FirstNotEmpty(
            name,
            ExtractMetaContent(html, "property", "og:title"),
            ExtractMetaContent(html, "name", "twitter:title"),
            ExtractTagText(html, "h1"),
            ExtractTagText(html, "title"));

        price = ExtractPriceMeta(html);
        if (price is not null)
        {
            return new WebPagePriceExtractionResult(
                name,
                price.Amount,
                PriceExtractionMethod.Meta,
                WebPagePriceAvailability.NumericPrice,
                price.Currency,
                price.Unit);
        }

        price = ExtractItemPropPrice(html);
        if (price is not null)
        {
            return new WebPagePriceExtractionResult(
                name,
                price.Amount,
                PriceExtractionMethod.ItemProp,
                WebPagePriceAvailability.NumericPrice,
                price.Currency,
                price.Unit);
        }

        price = ExtractEmbeddedPrice(html);
        if (price is not null)
        {
            return new WebPagePriceExtractionResult(
                name,
                price.Amount,
                PriceExtractionMethod.TextPattern,
                WebPagePriceAvailability.NumericPrice,
                price.Currency,
                price.Unit);
        }

        var text = StripHtml(html);
        price = ExtractTextPrice(text);

        if (price is not null)
        {
            return new WebPagePriceExtractionResult(
                name,
                price.Amount,
                PriceExtractionMethod.TextPattern,
                WebPagePriceAvailability.NumericPrice,
                price.Currency,
                price.Unit);
        }

        return new WebPagePriceExtractionResult(
            name,
            null,
            PriceExtractionMethod.Unknown,
            PriceOnRequestRegex().IsMatch(text)
                ? WebPagePriceAvailability.PriceOnRequest
                : WebPagePriceAvailability.Unknown);
    }

    private static string ExtractJsonLdName(string html)
    {
        foreach (var product in EnumerateJsonLdProducts(html))
        {
            if (product.TryGetProperty("name", out var name) &&
                name.ValueKind == JsonValueKind.String)
            {
                return CleanText(name.GetString());
            }
        }

        return string.Empty;
    }

    private static ParsedPrice? ExtractJsonLdPrice(string html)
    {
        foreach (var product in EnumerateJsonLdProducts(html))
        {
            if (!product.TryGetProperty("offers", out var offers))
                continue;

            var offer = offers.ValueKind == JsonValueKind.Array
                ? offers.EnumerateArray().FirstOrDefault()
                : offers;

            if (offer.ValueKind != JsonValueKind.Object ||
                !offer.TryGetProperty("price", out var price))
            {
                continue;
            }

            var amount = PriceNormalizer.Parse(JsonElementToString(price));
            if (amount is null)
                continue;

            var currency = offer.TryGetProperty("priceCurrency", out var priceCurrency)
                ? JsonElementToString(priceCurrency)
                : null;

            return ParsedPrice.Create(amount.Value, currency);
        }

        return null;
    }

    private static IEnumerable<JsonElement> EnumerateJsonLdProducts(string html)
    {
        foreach (Match match in JsonLdScriptRegex().Matches(html))
        {
            var json = WebUtility.HtmlDecode(match.Groups["json"].Value);
            if (string.IsNullOrWhiteSpace(json))
                continue;

            var document = TryParseJson(json);
            if (document is null)
                continue;

            using (document)
            {
                foreach (var item in EnumerateJsonItems(document.RootElement))
                {
                    var product = FindProduct(item);
                    if (product is not null)
                        yield return product.Value.Clone();
                }
            }
        }
    }

    private static JsonDocument? TryParseJson(string json)
    {
        try
        {
            return JsonDocument.Parse(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static IEnumerable<JsonElement> EnumerateJsonItems(JsonElement element)
    {
        if (element.ValueKind == JsonValueKind.Array)
        {
            foreach (var item in element.EnumerateArray())
                yield return item;
        }
        else
        {
            yield return element;
        }
    }

    private static JsonElement? FindProduct(JsonElement element)
    {
        if (element.ValueKind != JsonValueKind.Object)
            return null;

        if (IsProductType(element))
            return element;

        if (!element.TryGetProperty("@graph", out var graph) ||
            graph.ValueKind != JsonValueKind.Array)
        {
            return null;
        }

        foreach (var item in graph.EnumerateArray())
        {
            var product = FindProduct(item);
            if (product is not null)
                return product;
        }

        return null;
    }

    private static bool IsProductType(JsonElement element)
    {
        if (!element.TryGetProperty("@type", out var type))
            return false;

        if (type.ValueKind == JsonValueKind.String)
            return string.Equals(type.GetString(), "Product", StringComparison.OrdinalIgnoreCase);

        if (type.ValueKind != JsonValueKind.Array)
            return false;

        return type.EnumerateArray()
            .Any(x => x.ValueKind == JsonValueKind.String &&
                      string.Equals(x.GetString(), "Product", StringComparison.OrdinalIgnoreCase));
    }

    private static ParsedPrice? ExtractPriceMeta(string html)
    {
        return FirstPrice(
            ExtractMetaContent(html, "property", "product:price:amount"),
            ExtractMetaContent(html, "itemprop", "price"));
    }

    private static ParsedPrice? ExtractItemPropPrice(string html)
    {
        var match = ItemPropPriceRegex().Match(html);
        if (!match.Success)
            return null;

        var content = match.Groups["content"].Success
            ? match.Groups["content"].Value
            : StripHtml(match.Groups["text"].Value);

        return ParsePrice(content);
    }

    private static ParsedPrice? ExtractEmbeddedPrice(string html)
    {
        foreach (Match match in DataPriceRegex().Matches(html))
        {
            var price = ParsePrice(match.Groups["price"].Value);
            if (price is not null)
                return price;
        }

        foreach (Match match in ScriptPriceRegex().Matches(html))
        {
            var price = ParsePrice(match.Groups["price"].Value);
            if (price is not null)
                return price;
        }

        return null;
    }

    private static ParsedPrice? ExtractTextPrice(string text)
    {
        var priceWithUnit = PriceWithUnitRegex().Match(text);
        if (priceWithUnit.Success)
        {
            var price = PriceNormalizer.Parse(priceWithUnit.Groups["price"].Value);
            if (price is not null)
            {
                return ParsedPrice.Create(
                    price.Value,
                    priceWithUnit.Groups["currency"].Value,
                    priceWithUnit.Groups["unit"].Value);
            }
        }

        var priceWithCurrency = PriceWithCurrencyRegex().Match(text);
        if (!priceWithCurrency.Success)
            return null;

        var amount = PriceNormalizer.Parse(priceWithCurrency.Groups["price"].Value);
        return amount is null
            ? null
            : ParsedPrice.Create(amount.Value, priceWithCurrency.Groups["currency"].Value);
    }

    private static ParsedPrice? FirstPrice(params string[] values)
    {
        foreach (var value in values)
        {
            var price = ParsePrice(value);
            if (price is not null)
                return price;
        }

        return null;
    }

    private static ParsedPrice? ParsePrice(string? value)
    {
        var amount = PriceNormalizer.Parse(value);
        return amount is null
            ? null
            : ParsedPrice.Create(amount.Value);
    }

    private static string ExtractMetaContent(
        string html,
        string attributeName,
        string attributeValue)
    {
        foreach (Match match in MetaTagRegex().Matches(html))
        {
            var tag = match.Value;
            if (!HasAttribute(tag, attributeName, attributeValue))
                continue;

            var content = AttributeRegex("content").Match(tag);
            if (content.Success)
                return CleanText(WebUtility.HtmlDecode(content.Groups["value"].Value));
        }

        return string.Empty;
    }

    private static string ExtractTagText(string html, string tag)
    {
        var match = Regex.Match(
            html,
            $@"<\s*{tag}\b[^>]*>(?<text>.*?)<\s*/\s*{tag}\s*>",
            RegexOptions.IgnoreCase | RegexOptions.Singleline);

        return match.Success
            ? CleanText(StripHtml(match.Groups["text"].Value))
            : string.Empty;
    }

    private static bool HasAttribute(string tag, string attributeName, string attributeValue)
    {
        var match = AttributeRegex(attributeName).Match(tag);
        return match.Success &&
               string.Equals(match.Groups["value"].Value, attributeValue, StringComparison.OrdinalIgnoreCase);
    }

    private static string StripHtml(string html)
    {
        var withoutScripts = ScriptAndStyleRegex().Replace(html, " ");
        var withoutTags = HtmlTagRegex().Replace(withoutScripts, " ");
        return CleanText(WebUtility.HtmlDecode(withoutTags));
    }

    private static string FirstNotEmpty(params string[] values)
    {
        return values.FirstOrDefault(x => !string.IsNullOrWhiteSpace(x)) ?? string.Empty;
    }

    private static string CleanText(string? value)
    {
        return string.Join(" ", (value ?? string.Empty).Split((char[]?)null, StringSplitOptions.RemoveEmptyEntries));
    }

    private static string JsonElementToString(JsonElement element)
    {
        return element.ValueKind switch
        {
            JsonValueKind.String => element.GetString() ?? string.Empty,
            JsonValueKind.Number => element.GetRawText(),
            _ => element.ToString()
        };
    }

    private static Regex AttributeRegex(string attributeName)
    {
        return new Regex(
            $@"\b{Regex.Escape(attributeName)}\s*=\s*[""'](?<value>.*?)[""']",
            RegexOptions.IgnoreCase | RegexOptions.Singleline);
    }

    private sealed record ParsedPrice(decimal Amount, string Currency, string Unit)
    {
        /// <summary>
        /// Создает доменную сущность WebPrices с проверкой инвариантов.
        /// </summary>
        public static ParsedPrice Create(
            decimal amount,
            string? currency = null,
            string? unit = null)
        {
            return new ParsedPrice(
                amount,
                PriceMeasurementNormalizer.NormalizeCurrency(currency),
                PriceMeasurementNormalizer.NormalizeUnit(unit));
        }
    }

    [GeneratedRegex(@"<script\b[^>]*type\s*=\s*[""']application/ld\+json[""'][^>]*>(?<json>.*?)</script>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex JsonLdScriptRegex();

    [GeneratedRegex(@"<meta\b[^>]*>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex MetaTagRegex();

    [GeneratedRegex(@"<(?<tag>[a-zA-Z0-9]+)\b[^>]*itemprop\s*=\s*[""']price[""'][^>]*(?:content\s*=\s*[""'](?<content>.*?)[""'])?[^>]*>(?<text>.*?)</\k<tag>>|<meta\b[^>]*itemprop\s*=\s*[""']price[""'][^>]*content\s*=\s*[""'](?<content>.*?)[""'][^>]*>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex ItemPropPriceRegex();

    [GeneratedRegex(@"\b(?:data-price|data-product-price|data-offer-price)\s*=\s*[""'](?<price>\d[\d\s\u00a0.,]*)[""']", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex DataPriceRegex();

    [GeneratedRegex(@"[""'](?:price|priceValue|currentPrice|basePrice|offerPrice)[""']\s*:\s*[""']?(?<price>\d[\d\s\u00a0.,]*)[""']?", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex ScriptPriceRegex();

    [GeneratedRegex(@"(?<price>(?:\d{1,3}(?:[\s\u00a0]\d{3})+|\d+)(?:[,.]\d{1,2})?)\s*(?<currency>₽|руб\.?|р\.?)\s*(?:/|за)\s*(?<unit>км|километр(?:а|ов)?|м|метр(?:а|ов)?|шт\.?|штук[аи]?|упак\.?|бухт[ауы]?)", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex PriceWithUnitRegex();

    [GeneratedRegex(@"(?<price>(?:\d{1,3}(?:[\s\u00a0]\d{3})+|\d+)(?:[,.]\d{1,2})?)\s*(?<currency>₽|руб\.?|р\.)", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex PriceWithCurrencyRegex();

    [GeneratedRegex(@"цена\s+по\s+запросу|стоимость\s+по\s+запросу|цену\s+уточн|уточн(?:яйте|ить)\s+цену", RegexOptions.IgnoreCase | RegexOptions.Compiled)]
    private static partial Regex PriceOnRequestRegex();

    [GeneratedRegex(@"<(script|style)\b[^>]*>.*?</\1>", RegexOptions.IgnoreCase | RegexOptions.Singleline)]
    private static partial Regex ScriptAndStyleRegex();

    [GeneratedRegex(@"<[^>]+>", RegexOptions.Compiled)]
    private static partial Regex HtmlTagRegex();
}
