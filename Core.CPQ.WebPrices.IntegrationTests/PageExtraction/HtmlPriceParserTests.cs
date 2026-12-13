using Core.CPQ.WebPrices.Application.PriceSearch.Providers;
using Core.CPQ.WebPrices.Domain.PriceSearch;
using Core.CPQ.WebPrices.Infrastructure.PageExtraction;

namespace Core.CPQ.WebPrices.IntegrationTests.PageExtraction;

public sealed class HtmlPriceParserTests
{
    [Fact]
    public void Parse_ExtractsJsonLdProductPrice()
    {
        const string html = """
            <html>
            <head>
              <script type="application/ld+json">
              {
                "@type": "Product",
                "name": "Светильник LED",
                "offers": { "price": "1234.50" }
              }
              </script>
            </head>
            </html>
            """;

        var result = HtmlPriceParser.Parse(html);

        Assert.Equal("Светильник LED", result.Name);
        Assert.Equal(1234.50m, result.Price);
        Assert.Equal(PriceExtractionMethod.JsonLd, result.Method);
    }

    [Fact]
    public void Parse_FallsBackToTextPricePattern()
    {
        const string html = """
            <html>
              <body>
                <h1>Блок питания</h1>
                <div>Цена: 2 990 руб.</div>
              </body>
            </html>
            """;

        var result = HtmlPriceParser.Parse(html);

        Assert.Equal("Блок питания", result.Name);
        Assert.Equal(2990m, result.Price);
        Assert.Equal("RUB", result.Currency);
        Assert.Equal(string.Empty, result.Unit);
        Assert.Equal(PriceExtractionMethod.TextPattern, result.Method);
    }

    [Fact]
    public void Parse_ExtractsTextPriceCurrencyAndUnit()
    {
        const string html = """
            <html>
              <body>
                <h1>Кабель силовой</h1>
                <div>Цена: 120 000 руб/км</div>
              </body>
            </html>
            """;

        var result = HtmlPriceParser.Parse(html);

        Assert.Equal("Кабель силовой", result.Name);
        Assert.Equal(120000m, result.Price);
        Assert.Equal("RUB", result.Currency);
        Assert.Equal("км", result.Unit);
        Assert.Equal(PriceExtractionMethod.TextPattern, result.Method);
    }

    [Fact]
    public void Parse_ExtractsDataPriceAttribute()
    {
        const string html = """
            <html>
              <body>
                <h1>Щит распределительный</h1>
                <div class="product-price" data-price="12 450.75"></div>
              </body>
            </html>
            """;

        var result = HtmlPriceParser.Parse(html);

        Assert.Equal("Щит распределительный", result.Name);
        Assert.Equal(12450.75m, result.Price);
        Assert.Equal(PriceExtractionMethod.TextPattern, result.Method);
    }

    [Fact]
    public void Parse_DoesNotTreatBreadcrumbPositionContentAsPrice()
    {
        const string html = """
            <html>
              <body>
                <h1>Металлорукав Р3-ЦПнг-LS 25 с протяжкой</h1>
                <meta itemprop="position" content="1" />
                <meta itemprop="position" content="2" />
              </body>
            </html>
            """;

        var result = HtmlPriceParser.Parse(html);

        Assert.Equal("Металлорукав Р3-ЦПнг-LS 25 с протяжкой", result.Name);
        Assert.Null(result.Price);
        Assert.Equal(WebPagePriceAvailability.Unknown, result.Availability);
    }

    [Fact]
    public void Parse_DoesNotTreatPostalCodeContentAsPrice()
    {
        const string html = """
            <html>
              <body>
                <h1>Кабель силовой ППГнг(А)-HF 5х4</h1>
                <span itemprop="address">
                  <meta itemProp="postalCode" content="191144" />
                </span>
              </body>
            </html>
            """;

        var result = HtmlPriceParser.Parse(html);

        Assert.Equal("Кабель силовой ППГнг(А)-HF 5х4", result.Name);
        Assert.Null(result.Price);
        Assert.Equal(WebPagePriceAvailability.Unknown, result.Availability);
    }

    [Fact]
    public void Parse_DetectsPriceOnRequest()
    {
        const string html = """
            <html>
              <body>
                <h1>Щит фасадного освещения</h1>
                <div class="price">Цена по запросу</div>
              </body>
            </html>
            """;

        var result = HtmlPriceParser.Parse(html);

        Assert.Equal("Щит фасадного освещения", result.Name);
        Assert.Null(result.Price);
        Assert.Equal(WebPagePriceAvailability.PriceOnRequest, result.Availability);
    }

    [Fact]
    public void Parse_ExtractsScriptPriceField()
    {
        const string html = """
            <html>
              <body>
                <h1>Автоматический выключатель</h1>
                <script>
                  window.product = { "priceValue": "3 199,90" };
                </script>
              </body>
            </html>
            """;

        var result = HtmlPriceParser.Parse(html);

        Assert.Equal("Автоматический выключатель", result.Name);
        Assert.Equal(3199.90m, result.Price);
        Assert.Equal(PriceExtractionMethod.TextPattern, result.Method);
    }
}
