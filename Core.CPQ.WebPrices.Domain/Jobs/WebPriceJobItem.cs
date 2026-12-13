using Core.CPQ.Framework.Common;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Domain.Jobs;

/// <summary>
/// Представляет одну строку Excel-файла, связанную с результатом уникального поискового запроса.
/// </summary>
public sealed class WebPriceJobItem : DomainEntity
{
    private WebPriceJobItem()
    {
    }

    /// <summary>
    /// Идентификатор задачи, которой принадлежит строка.
    /// </summary>
    public Guid JobId { get; private set; }

    /// <summary>
    /// Идентификатор результата уникального запроса, общего для одинаковых строк Excel.
    /// </summary>
    public Guid QueryResultId { get; private set; }

    /// <summary>
    /// Номер строки в исходном Excel-файле.
    /// </summary>
    public int RowNumber { get; private set; }

    /// <summary>
    /// Идентификатор товара из исходного файла или техническое значение, сформированное при чтении строки.
    /// </summary>
    public string ProductId { get; private set; } = string.Empty;

    /// <summary>
    /// Текущий статус обработки строки.
    /// </summary>
    public WebPriceItemStatus Status { get; private set; }

    /// <summary>
    /// Ошибка обработки строки, если поиск завершился неуспешно.
    /// </summary>
    public string Error { get; private set; } = string.Empty;

    /// <summary>
    /// Количество попыток обработки строки.
    /// </summary>
    public int Attempts { get; private set; }

    /// <summary>
    /// Дата и время первого запуска обработки строки.
    /// </summary>
    public DateTime? StartedAt { get; private set; }

    /// <summary>
    /// Дата и время завершения обработки строки.
    /// </summary>
    public DateTime? FinishedAt { get; private set; }

    /// <summary>
    /// Показывает, что строка еще не дошла до конечного результата обработки.
    /// </summary>
    public bool IsIncomplete =>
        Status is WebPriceItemStatus.Pending
            or WebPriceItemStatus.Processing
            or WebPriceItemStatus.WaitingSearchResult;

    /// <summary>
    /// Показывает, что строка завершена любым конечным результатом.
    /// </summary>
    public bool IsProcessed => !IsIncomplete;

    /// <summary>
    /// Показывает, что строка завершена успешным найденным результатом.
    /// </summary>
    public bool IsSuccessful => Status == WebPriceItemStatus.Found;

    /// <summary>
    /// Показывает, что строка завершена без успешного результата.
    /// </summary>
    public bool IsFailed => IsProcessed && !IsSuccessful;

    /// <summary>
    /// Показывает, что незавершенную строку можно отменить вместе с задачей.
    /// </summary>
    public bool CanBeCancelled => IsIncomplete;

    /// <summary>
    /// Показывает, что строка ожидает результат отложенного поискового запроса.
    /// </summary>
    public bool IsWaitingForSearchResult => Status is WebPriceItemStatus.WaitingSearchResult;

    /// <summary>
    /// Создает строку задачи по строке исходного Excel-файла и связывает ее с результатом запроса.
    /// </summary>
    public static WebPriceJobItem Create(
        Guid jobId,
        Guid queryResultId,
        int rowNumber,
        string productId)
    {
        if (jobId == Guid.Empty)
            throw new DomainException("JobId is required.");

        if (queryResultId == Guid.Empty)
            throw new DomainException("QueryResultId is required.");

        if (rowNumber <= 0)
            throw new DomainException("Row number must be greater than zero.");

        if (string.IsNullOrWhiteSpace(productId))
            throw new DomainException("ProductId is required.");

        return new WebPriceJobItem
        {
            Id = Guid.NewGuid(),
            JobId = jobId,
            QueryResultId = queryResultId,
            RowNumber = rowNumber,
            ProductId = productId,
            Status = WebPriceItemStatus.Pending
        };
    }

    /// <summary>
    /// Проверяет, можно ли сейчас взять строку в обработку.
    /// </summary>
    public bool CanBeProcessed()
    {
        return Status is WebPriceItemStatus.Pending
            or WebPriceItemStatus.Processing;
    }

    /// <summary>
    /// Переводит строку в обработку.
    /// </summary>
    public void StartProcessing(DateTime now)
    {
        if (!CanBeProcessed())
            throw new DomainException("Web price job item cannot be processed now.");

        Status = WebPriceItemStatus.Processing;
        Attempts++;
        StartedAt ??= now;
        FinishedAt = null;
        Error = string.Empty;
    }

    /// <summary>
    /// Обновляет денормализованное состояние обработки строки.
    /// </summary>
    internal void ApplyProcessingSnapshot(
        WebPriceItemStatus status,
        string error,
        DateTime? startedAt,
        DateTime? finishedAt)
    {
        Status = status;
        Error = error ?? string.Empty;
        StartedAt = startedAt;
        FinishedAt = finishedAt;
    }

    /// <summary>
    /// Переводит строку из ожидания поисковой выдачи в активный разбор найденных страниц.
    /// </summary>
    public void StartPageExtraction(DateTime now)
    {
        if (Status is not WebPriceItemStatus.WaitingSearchResult and not WebPriceItemStatus.Processing)
            throw new DomainException("Only item waiting for search result or processing can start page extraction.");

        Status = WebPriceItemStatus.Processing;
        StartedAt ??= now;
        Error = string.Empty;
    }

    /// <summary>
    /// Завершает строку успешно найденной ценой на основании общего результата запроса.
    /// </summary>
    public void MarkFound(DateTime finishedAt)
    {
        Status = WebPriceItemStatus.Found;
        StartedAt ??= finishedAt;
        FinishedAt = finishedAt;
        Error = string.Empty;
    }

    /// <summary>
    /// Завершает строку без цены, если поисковая выдача не вернула ссылок.
    /// </summary>
    public void MarkNoLinks(DateTime finishedAt)
    {
        CompleteWithoutPrice(WebPriceItemStatus.NoLinks, string.Empty, finishedAt);
    }

    /// <summary>
    /// Завершает строку без цены, если ссылки были найдены, но цена не распознана.
    /// </summary>
    public void MarkNoPriceFound(DateTime finishedAt)
    {
        CompleteWithoutPrice(WebPriceItemStatus.NoPriceFound, string.Empty, finishedAt);
    }

    /// <summary>
    /// Завершает строку без цены и сохраняет диагностическую причину.
    /// </summary>
    public void MarkNoPriceFound(string error, DateTime finishedAt)
    {
        CompleteWithoutPrice(WebPriceItemStatus.NoPriceFound, error, finishedAt);
    }

    /// <summary>
    /// Завершает строку ошибкой поискового запроса или парсинга.
    /// </summary>
    public void MarkSearchFailed(string error, DateTime finishedAt)
    {
        CompleteWithoutPrice(WebPriceItemStatus.SearchFailed, error, finishedAt);
    }

    /// <summary>
    /// Отменяет обработку строки.
    /// </summary>
    public void Cancel(DateTime finishedAt)
    {
        CompleteWithoutPrice(WebPriceItemStatus.Cancelled, string.Empty, finishedAt);
    }

    /// <summary>
    /// Возвращает строку в очередь для повторной обработки.
    /// </summary>
    public void Reset()
    {
        Status = WebPriceItemStatus.Pending;
        Error = string.Empty;
        StartedAt = null;
        FinishedAt = null;
    }

    private void CompleteWithoutPrice(WebPriceItemStatus status, string error, DateTime finishedAt)
    {
        Status = status;
        Error = error ?? string.Empty;
        StartedAt ??= finishedAt;
        FinishedAt = finishedAt;
    }
}
