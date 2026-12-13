using ClosedXML.Excel;
using Core.CPQ.WebPrices.Application.PriceSearch;
using Core.CPQ.WebPrices.Domain.PriceSearch;
using Core.CPQ.WebPrices.Infrastructure.Excel;

namespace Core.CPQ.WebPrices.Infrastructure.UnitTests.Excel;

public sealed class ClosedXmlWebPriceResultWriterTests
{
    [Fact]
    public async Task WriteAsync_WritesSelectedMinMaxPricesAndLinksBeforeAllSourceLinks()
    {
        await using var source = CreateWorkbook();
        await using var destination = new MemoryStream();
        var candidates = new[]
        {
            CreateCandidate(250m, "https://etm.ru/middle", sourceDomain: "etm.ru", sourcePriority: 100),
            CreateCandidate(100m, "https://example.com/min"),
            CreateCandidate(400m, "https://example.com/max")
        };
        var results = new[]
        {
            new WebPriceItemResult
            {
                RowNumber = 2,
                ProductId = "product-1",
                Query = "query",
                Status = WebPriceItemStatus.Found,
                Candidates = candidates
            }
        };

        await new ClosedXmlWebPriceResultWriter().WriteAsync(
            source,
            destination,
            results,
            new WebPriceExcelWriteOptions());

        destination.Position = 0;
        using var workbook = new XLWorkbook(destination);
        var worksheet = workbook.Worksheet(new WebPriceExcelWriteOptions().ResultSheetName);

        Assert.Equal("Статус", worksheet.Cell(1, 4).GetString());
        Assert.Equal("Выбранная цена", worksheet.Cell(1, 5).GetString());
        Assert.Equal("Исходная цена выбранной", worksheet.Cell(1, 6).GetString());
        Assert.Equal("URL выбранной цены", worksheet.Cell(1, 7).GetString());
        Assert.Equal("Источник выбранной цены", worksheet.Cell(1, 8).GetString());
        Assert.Equal("Причина приоритета", worksheet.Cell(1, 9).GetString());
        Assert.Equal("Минимальная цена", worksheet.Cell(1, 10).GetString());
        Assert.Equal("Исходная цена минимальной", worksheet.Cell(1, 11).GetString());
        Assert.Equal("URL минимальной цены", worksheet.Cell(1, 12).GetString());
        Assert.Equal("Максимальная цена", worksheet.Cell(1, 13).GetString());
        Assert.Equal("Исходная цена максимальной", worksheet.Cell(1, 14).GetString());
        Assert.Equal("URL максимальной цены", worksheet.Cell(1, 15).GetString());
        Assert.Equal("Ошибка", worksheet.Cell(1, 16).GetString());
        Assert.Equal("Цена найдена", worksheet.Cell(2, 4).GetString());
        Assert.Equal("250 руб", worksheet.Cell(2, 5).GetString());
        Assert.True(worksheet.Cell(2, 6).IsEmpty());
        Assert.Equal("https://etm.ru/middle", worksheet.Cell(2, 7).GetString());
        Assert.Equal("etm.ru", worksheet.Cell(2, 8).GetString());
        Assert.Equal("Приоритетный источник: etm.ru", worksheet.Cell(2, 9).GetString());
        Assert.Equal("100 руб", worksheet.Cell(2, 10).GetString());
        Assert.True(worksheet.Cell(2, 11).IsEmpty());
        Assert.Equal("https://example.com/min", worksheet.Cell(2, 12).GetString());
        Assert.Equal("400 руб", worksheet.Cell(2, 13).GetString());
        Assert.True(worksheet.Cell(2, 14).IsEmpty());
        Assert.Equal("https://example.com/max", worksheet.Cell(2, 15).GetString());
        Assert.Equal("https://etm.ru/middle", worksheet.Cell(2, 7).GetHyperlink().ExternalAddress.ToString());
        Assert.Equal("https://example.com/min", worksheet.Cell(2, 12).GetHyperlink().ExternalAddress.ToString());
        Assert.Equal("https://example.com/max", worksheet.Cell(2, 15).GetHyperlink().ExternalAddress.ToString());
        Assert.Equal("URL источника 1", worksheet.Cell(1, 17).GetString());
        Assert.Equal("https://etm.ru/middle", worksheet.Cell(2, 17).GetString());
        Assert.Equal("https://example.com/min", worksheet.Cell(2, 18).GetString());
        Assert.Equal("https://example.com/max", worksheet.Cell(2, 19).GetString());
        Assert.True(worksheet.Column(5).Width >= 18);
        Assert.True(worksheet.Column(9).Width >= 18);
    }

    [Fact]
    public async Task WriteAsync_LeavesPriceAndLinkCellsEmptyWhenThereAreNoCandidates()
    {
        await using var source = CreateWorkbook();
        await using var destination = new MemoryStream();
        var results = new[]
        {
            new WebPriceItemResult
            {
                RowNumber = 2,
                ProductId = "product-1",
                Query = "query",
                Status = WebPriceItemStatus.NoPriceFound
            }
        };

        await new ClosedXmlWebPriceResultWriter().WriteAsync(
            source,
            destination,
            results,
            new WebPriceExcelWriteOptions());

        destination.Position = 0;
        using var workbook = new XLWorkbook(destination);
        var worksheet = workbook.Worksheet(new WebPriceExcelWriteOptions().ResultSheetName);

        Assert.Equal("Цена не найдена", worksheet.Cell(2, 4).GetString());
        Assert.All(Enumerable.Range(5, 11), column => Assert.True(worksheet.Cell(2, column).IsEmpty()));
    }

    [Fact]
    public async Task WriteAsync_WritesPriceOnRequestWhenNoNumericCandidatesWereFound()
    {
        await using var source = CreateWorkbook();
        await using var destination = new MemoryStream();
        var results = new[]
        {
            new WebPriceItemResult
            {
                RowNumber = 2,
                ProductId = "product-1",
                Query = "query",
                Status = WebPriceItemStatus.NoPriceFound,
                Error = "Цена по запросу. Источники: https://example.com/product"
            }
        };

        await new ClosedXmlWebPriceResultWriter().WriteAsync(
            source,
            destination,
            results,
            new WebPriceExcelWriteOptions());

        destination.Position = 0;
        using var workbook = new XLWorkbook(destination);
        var worksheet = workbook.Worksheet(new WebPriceExcelWriteOptions().ResultSheetName);

        Assert.Equal("Цена по запросу", worksheet.Cell(2, 4).GetString());
        Assert.Equal("Цена по запросу", worksheet.Cell(2, 5).GetString());
        Assert.Equal("Цена по запросу", worksheet.Cell(2, 10).GetString());
        Assert.Equal("Цена по запросу", worksheet.Cell(2, 13).GetString());
    }

    [Fact]
    public async Task WriteAsync_WritesConvertedAndSourcePriceWithCurrencyAndUnit()
    {
        await using var source = CreateWorkbook();
        await using var destination = new MemoryStream();
        var candidate = new WebPriceCandidate
        {
            Query = "query",
            UnitPrice = 120m,
            Currency = "RUB",
            Unit = "м",
            SourcePrice = 120000m,
            SourceCurrency = "RUB",
            SourceUnit = "км",
            ConversionFactor = 0.001m,
            SourceUrl = "https://example.com/km"
        };
        var results = new[]
        {
            new WebPriceItemResult
            {
                RowNumber = 2,
                ProductId = "product-1",
                Query = "query",
                Status = WebPriceItemStatus.Found,
                Candidates = [candidate]
            }
        };

        await new ClosedXmlWebPriceResultWriter().WriteAsync(
            source,
            destination,
            results,
            new WebPriceExcelWriteOptions());

        destination.Position = 0;
        using var workbook = new XLWorkbook(destination);
        var worksheet = workbook.Worksheet(new WebPriceExcelWriteOptions().ResultSheetName);

        Assert.Equal("120 руб/м", worksheet.Cell(2, 5).GetString());
        Assert.Equal("120000 руб/км", worksheet.Cell(2, 6).GetString());
        Assert.Equal("120 руб/м", worksheet.Cell(2, 10).GetString());
        Assert.Equal("120000 руб/км", worksheet.Cell(2, 11).GetString());
        Assert.Equal("120 руб/м", worksheet.Cell(2, 13).GetString());
        Assert.Equal("120000 руб/км", worksheet.Cell(2, 14).GetString());
    }

    private static MemoryStream CreateWorkbook()
    {
        var stream = new MemoryStream();
        using (var workbook = new XLWorkbook())
        {
            workbook.Worksheets.Add("Source");
            workbook.SaveAs(stream);
        }

        stream.Position = 0;
        return stream;
    }

    private static WebPriceCandidate CreateCandidate(
        decimal price,
        string url,
        string sourceDomain = "example.com",
        int sourcePriority = 0) => new()
    {
        Query = "query",
        UnitPrice = price,
        SourceUrl = url,
        SourceDomain = sourceDomain,
        SourcePriority = sourcePriority,
        SourcePriorityReason = sourcePriority > 0 ? $"Приоритетный источник: {sourceDomain}" : string.Empty
    };
}
