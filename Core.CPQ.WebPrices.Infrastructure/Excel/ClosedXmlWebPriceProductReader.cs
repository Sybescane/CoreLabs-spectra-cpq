using ClosedXML.Excel;
using Core.CPQ.WebPrices.Application.PriceSearch;
using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Infrastructure.Excel;

/// <summary>
/// Компонент чтения входного Excel-файла WebPrices.
/// </summary>
internal sealed class ClosedXmlWebPriceProductReader : IWebPriceProductReader
{
    private static readonly string[] DefaultProductColumns =
    [
        "товар",
        "product",
        "name",
        "название",
        "наименование"
    ];

    private static readonly string[] DefaultTypeColumns = ["тип", "type"];
    private static readonly string[] DefaultIdColumns = ["id", "№", "#", "no", "number", "номер"];

    /// <summary>
    /// Читает товары из входного Excel-файла.
    /// </summary>
    public Task<IReadOnlyCollection<WebPriceProduct>> ReadAsync(
        Stream source,
        WebPriceExcelReadOptions options,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(options);

        using var workbook = new XLWorkbook(source);
        var worksheet = workbook.Worksheets.First();
        var firstRow = worksheet.FirstRowUsed();
        if (firstRow is null)
            return Task.FromResult<IReadOnlyCollection<WebPriceProduct>>([]);

        var headerValues = firstRow.CellsUsed()
            .Select(x => x.GetFormattedString())
            .ToArray();

        var productColumn = DetectColumn(headerValues, options.ProductColumn, DefaultProductColumns);
        var hasHeader = productColumn is not null;
        productColumn ??= 1;

        var typeColumn = DetectColumn(headerValues, null, DefaultTypeColumns);
        var idColumn = DetectColumn(headerValues, null, DefaultIdColumns);
        var startRow = hasHeader ? firstRow.RowNumber() + 1 : firstRow.RowNumber();
        var lastRow = worksheet.LastRowUsed()?.RowNumber() ?? 0;

        var products = new List<WebPriceProduct>();

        for (var rowNumber = startRow; rowNumber <= lastRow; rowNumber++)
        {
            ct.ThrowIfCancellationRequested();

            var row = worksheet.Row(rowNumber);
            var productCell = row.Cell(productColumn.Value);
            var productText = productCell.GetFormattedString().Trim();

            if (string.IsNullOrWhiteSpace(productText))
                continue;

            // if (!HasWhiteBackground(productCell))
            //     continue;

            var typeText = typeColumn is null
                ? string.Empty
                : row.Cell(typeColumn.Value).GetFormattedString().Trim();

            var query = JoinQueryParts(productText, typeText);
            if (string.IsNullOrWhiteSpace(query))
                continue;

            var productId = idColumn is null
                ? rowNumber.ToString()
                : row.Cell(idColumn.Value).GetFormattedString().Trim();

            if (string.IsNullOrWhiteSpace(productId))
                productId = rowNumber.ToString();

            products.Add(new WebPriceProduct(rowNumber, productId, query));
        }

        return Task.FromResult<IReadOnlyCollection<WebPriceProduct>>(products);
    }

    private static int? DetectColumn(
        IReadOnlyList<string> headerValues,
        string? requested,
        IReadOnlyCollection<string> defaults)
    {
        if (!string.IsNullOrWhiteSpace(requested))
        {
            var requestedNormalized = Normalize(requested);
            for (var i = 0; i < headerValues.Count; i++)
            {
                if (Normalize(headerValues[i]) == requestedNormalized)
                    return i + 1;
            }

            throw new InvalidOperationException($"Product column not found: {requested}");
        }

        foreach (var expected in defaults)
        {
            var expectedNormalized = Normalize(expected);
            for (var i = 0; i < headerValues.Count; i++)
            {
                if (Normalize(headerValues[i]) == expectedNormalized)
                    return i + 1;
            }
        }

        return null;
    }

    private static bool HasWhiteBackground(IXLCell cell)
    {
        var fill = cell.Style.Fill;
        if (fill.PatternType == XLFillPatternValues.None)
            return true;

        var color = fill.BackgroundColor;
        if (color.ColorType == XLColorType.Color)
            return color.Color.ToArgb() == XLColor.White.Color.ToArgb();

        if (color.ColorType == XLColorType.Indexed)
            return color.Indexed == 9;

        return false;
    }

    private static string JoinQueryParts(params string[] parts)
    {
        return string.Join(" ", parts.Where(x => !string.IsNullOrWhiteSpace(x)));
    }

    private static string Normalize(string? value)
    {
        return (value ?? string.Empty)
            .Trim()
            .Trim('"', '\'', '«', '»')
            .Trim()
            .ToLowerInvariant();
    }
}
