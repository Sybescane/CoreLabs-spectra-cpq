using ClosedXML.Excel;
using Core.CPQ.WebPrices.Application.PriceSearch;
using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Infrastructure.Excel;

/// <summary>
/// Компонент записи итогового Excel-файла WebPrices.
/// </summary>
internal sealed class ClosedXmlWebPriceResultWriter : IWebPriceResultWriter
{
    /// <summary>
    /// Записывает лист результатов в итоговый Excel-файл.
    /// </summary>
    public Task WriteAsync(
        Stream source,
        Stream destination,
        IReadOnlyCollection<WebPriceItemResult> results,
        WebPriceExcelWriteOptions options,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(source);
        ArgumentNullException.ThrowIfNull(destination);
        ArgumentNullException.ThrowIfNull(results);
        ArgumentNullException.ThrowIfNull(options);

        using var workbook = new XLWorkbook(source);
        if (workbook.Worksheets.TryGetWorksheet(options.ResultSheetName, out var existing))
            existing.Delete();

        var worksheet = workbook.Worksheets.Add(options.ResultSheetName);
        var maxSourceUrls = results
            .Select(x => x.Candidates.Count)
            .DefaultIfEmpty(0)
            .Max();

        WriteHeader(worksheet, maxSourceUrls);

        var rowNumber = 2;
        foreach (var result in results)
        {
            ct.ThrowIfCancellationRequested();

            worksheet.Cell(rowNumber, 1).Value = result.ProductId;
            worksheet.Cell(rowNumber, 2).Value = result.RowNumber;
            worksheet.Cell(rowNumber, 3).Value = result.Query;
            worksheet.Cell(rowNumber, 4).Value = GetLocalizedStatus(result);
            var selectedCandidate = result.Candidates.FirstOrDefault();
            var minCandidate = result.Candidates.MinBy(candidate => candidate.UnitPrice);
            var maxCandidate = result.Candidates.MaxBy(candidate => candidate.UnitPrice);

            WritePrice(worksheet.Cell(rowNumber, 5), selectedCandidate, result);
            WriteSourcePrice(worksheet.Cell(rowNumber, 6), selectedCandidate);
            WriteLink(worksheet.Cell(rowNumber, 7), selectedCandidate?.SourceUrl);
            worksheet.Cell(rowNumber, 8).Value = selectedCandidate?.SourceDomain ?? string.Empty;
            worksheet.Cell(rowNumber, 9).Value = selectedCandidate?.SourcePriorityReason ?? string.Empty;

            WritePrice(worksheet.Cell(rowNumber, 10), minCandidate, result);
            WriteSourcePrice(worksheet.Cell(rowNumber, 11), minCandidate);
            WriteLink(worksheet.Cell(rowNumber, 12), minCandidate?.SourceUrl);
            WritePrice(worksheet.Cell(rowNumber, 13), maxCandidate, result);
            WriteSourcePrice(worksheet.Cell(rowNumber, 14), maxCandidate);
            WriteLink(worksheet.Cell(rowNumber, 15), maxCandidate?.SourceUrl);
            worksheet.Cell(rowNumber, 16).Value = result.Error;

            var sourceColumn = 17;
            foreach (var candidate in result.Candidates)
            {
                WriteLink(worksheet.Cell(rowNumber, sourceColumn++), candidate.SourceUrl);
            }

            rowNumber++;
        }

        AdjustColumnWidths(worksheet);
        workbook.SaveAs(destination);

        return Task.CompletedTask;
    }

    private static void WritePrice(
        IXLCell cell,
        WebPriceCandidate? candidate,
        WebPriceItemResult result)
    {
        if (candidate is not null)
        {
            cell.Value = FormatPrice(candidate.UnitPrice, candidate.Currency, candidate.Unit);
            return;
        }

        if (IsPriceOnRequest(result))
            cell.Value = "Цена по запросу";
    }

    private static void WriteSourcePrice(IXLCell cell, WebPriceCandidate? candidate)
    {
        if (candidate is null || candidate.ConversionFactor is null)
            return;

        cell.Value = FormatPrice(
            candidate.SourcePrice,
            candidate.SourceCurrency,
            candidate.SourceUnit);
    }

    private static void WriteLink(IXLCell cell, string? sourceUrl)
    {
        if (string.IsNullOrWhiteSpace(sourceUrl))
            return;

        cell.Value = sourceUrl;
        cell.SetHyperlink(new XLHyperlink(sourceUrl));
        cell.Style.Font.FontColor = XLColor.FromHtml("#0563C1");
        cell.Style.Font.Underline = XLFontUnderlineValues.Single;
    }

    private static void WriteHeader(IXLWorksheet worksheet, int maxSourceUrls)
    {
        var headers = new List<string>
        {
            "ID",
            "Строка",
            "Запрос",
            "Статус",
            "Выбранная цена",
            "Исходная цена выбранной",
            "URL выбранной цены",
            "Источник выбранной цены",
            "Причина приоритета",
            "Минимальная цена",
            "Исходная цена минимальной",
            "URL минимальной цены",
            "Максимальная цена",
            "Исходная цена максимальной",
            "URL максимальной цены",
            "Ошибка"
        };

        headers.AddRange(Enumerable.Range(1, maxSourceUrls).Select(x => $"URL источника {x}"));

        for (var i = 0; i < headers.Count; i++)
        {
            var cell = worksheet.Cell(1, i + 1);
            cell.Value = headers[i];
            cell.Style.Font.Bold = true;
        }
    }

    private static void AdjustColumnWidths(IXLWorksheet worksheet)
    {
        foreach (var column in worksheet.ColumnsUsed())
        {
            column.AdjustToContents();
            column.Width = Math.Clamp(column.Width, 18, 110);
        }
    }

    private static string GetLocalizedStatus(WebPriceItemResult result)
    {
        if (IsPriceOnRequest(result))
            return "Цена по запросу";

        return result.Status switch
        {
            WebPriceItemStatus.Pending => "Ожидает обработки",
            WebPriceItemStatus.Processing => "В обработке",
            WebPriceItemStatus.Found => "Цена найдена",
            WebPriceItemStatus.NoLinks => "Ссылки не найдены",
            WebPriceItemStatus.NoPriceFound => "Цена не найдена",
            WebPriceItemStatus.SearchFailed => "Ошибка поиска",
            WebPriceItemStatus.Cancelled => "Отменена",
            WebPriceItemStatus.WaitingSearchResult => "Ожидает результат поиска",
            _ => result.Status.ToString()
        };
    }

    private static bool IsPriceOnRequest(WebPriceItemResult result)
    {
        return result.Status == WebPriceItemStatus.NoPriceFound &&
               result.Error.StartsWith("Цена по запросу", StringComparison.OrdinalIgnoreCase);
    }

    private static string FormatPrice(decimal price, string currency, string unit)
    {
        var formatted = $"{PriceNormalizer.Format(price)} {PriceMeasurementNormalizer.FormatCurrency(currency)}";
        return string.IsNullOrWhiteSpace(unit)
            ? formatted
            : $"{formatted}/{unit}";
    }
}
