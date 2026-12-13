using Core.CPQ.Framework.Common;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Domain.Jobs;

/// <summary>
/// Представляет задачу обработки Excel-файла для поиска цен в интернете.
/// </summary>
public sealed class WebPriceJob : DomainEntity
{
    private readonly List<WebPriceJobItem> _items = [];
    private readonly List<WebPriceQueryResult> _queryResults = [];

    private WebPriceJob()
    {
    }

    /// <summary>
    /// Идентификатор компании, для которой запущена обработка.
    /// </summary>
    public Guid CompanyId { get; private set; }

    /// <summary>
    /// Имя исходного Excel-файла, полученное от пользователя.
    /// </summary>
    public string OriginalFileName { get; private set; } = string.Empty;

    /// <summary>
    /// Имя объекта исходного файла в файловом хранилище.
    /// </summary>
    public string SourceObjectName { get; private set; } = string.Empty;

    /// <summary>
    /// Имя объекта итогового файла в файловом хранилище.
    /// </summary>
    public string ResultObjectName { get; private set; } = string.Empty;

    /// <summary>
    /// Текущий статус задачи обработки.
    /// </summary>
    public WebPriceJobStatus Status { get; private set; }

    /// <summary>
    /// Максимальное количество ссылок поисковой выдачи, которое нужно анализировать для одной позиции.
    /// </summary>
    public int MaxLinks { get; private set; }

    /// <summary>
    /// Режим получения поисковой выдачи для позиций задачи.
    /// </summary>
    public WebPriceSearchMode SearchMode { get; private set; }

    /// <summary>
    /// Название колонки Excel, из которой берется поисковый запрос товара.
    /// </summary>
    public string? ProductColumn { get; private set; }

    /// <summary>
    /// Дата и время первого запуска обработки.
    /// </summary>
    public DateTime? StartedAt { get; private set; }

    /// <summary>
    /// Дата и время завершения задачи.
    /// </summary>
    public DateTime? FinishedAt { get; private set; }

    /// <summary>
    /// Дата и время отмены задачи.
    /// </summary>
    public DateTime? CancelledAt { get; private set; }

    /// <summary>
    /// Последняя ошибка, из-за которой задача перешла в ошибочный статус.
    /// </summary>
    public string LastError { get; private set; } = string.Empty;

    /// <summary>
    /// Аудит создания и последнего изменения задачи.
    /// </summary>
    public AuditInfo AuditInfo { get; private set; } = null!;

    /// <summary>
    /// Позиции исходного Excel-файла, которые нужно обработать в рамках задачи.
    /// </summary>
    public IReadOnlyCollection<WebPriceJobItem> Items => _items;

    /// <summary>
    /// Уникальные результаты поисковых запросов, общие для одинаковых строк Excel.
    /// </summary>
    public IReadOnlyCollection<WebPriceQueryResult> QueryResults => _queryResults;

    /// <summary>
    /// Возвращает позиции в порядке обработки строк исходного файла.
    /// </summary>
    public IReadOnlyCollection<WebPriceJobItem> GetItemsInProcessingOrder()
    {
        return _items
            .OrderBy(x => x.RowNumber)
            .ToArray();
    }

    /// <summary>
    /// Общее количество строк задачи.
    /// </summary>
    public int TotalItems => _items.Count;

    /// <summary>
    /// Количество строк, завершенных любым конечным результатом.
    /// </summary>
    public int ProcessedItems => _items.Count(x => x.IsProcessed);

    /// <summary>
    /// Количество строк, по которым найдена цена.
    /// </summary>
    public int SuccessItems => _items.Count(x => x.IsSuccessful);

    /// <summary>
    /// Количество строк, завершенных без найденной цены.
    /// </summary>
    public int FailedItems => _items.Count(x => x.IsFailed);

    /// <summary>
    /// Показывает, что все строки получили конечный результат и можно формировать итоговый файл.
    /// </summary>
    public bool CanBeCompleted => _items.All(x => x.IsProcessed)
        && _queryResults.All(x => x.IsProcessed);

    /// <summary>
    /// Показывает, что среди завершенных строк есть ошибки или предупреждения.
    /// </summary>
    public bool HasFailedItems => _items.Any(x => x.IsFailed)
        || _queryResults.Any(x => x.IsFailed);

    /// <summary>
    /// Создает новую задачу обработки загруженного Excel-файла.
    /// </summary>
    public static WebPriceJob Create(
        Guid companyId,
        AuditInfo auditInfo,
        string originalFileName,
        string sourceObjectName,
        int maxLinks,
        string? productColumn,
        Guid? id = null,
        WebPriceSearchMode searchMode = WebPriceSearchMode.Sync)
    {
        if (companyId == Guid.Empty)
            throw new DomainException("CompanyId is required.");

        if (id == Guid.Empty)
            throw new DomainException("Job id is required.");

        if (auditInfo is null)
            throw new DomainException("Audit info is required.");

        if (auditInfo.CreatedBy == Guid.Empty)
            throw new DomainException("Audit user id is required.");

        if (string.IsNullOrWhiteSpace(originalFileName))
            throw new DomainException("Original file name is required.");

        if (string.IsNullOrWhiteSpace(sourceObjectName))
            throw new DomainException("Source object name is required.");

        if (maxLinks <= 0)
            throw new DomainException("MaxLinks must be greater than zero.");

        return new WebPriceJob
        {
            Id = id ?? Guid.NewGuid(),
            CompanyId = companyId,
            OriginalFileName = originalFileName,
            SourceObjectName = sourceObjectName,
            Status = WebPriceJobStatus.Queued,
            MaxLinks = maxLinks,
            SearchMode = searchMode,
            ProductColumn = productColumn,
            AuditInfo = auditInfo
        };
    }

    /// <summary>
    /// Добавляет позицию из исходного Excel-файла в задачу обработки, создавая общий результат запроса при необходимости.
    /// </summary>
    public WebPriceJobItem AddItem(int rowNumber, string productId, string query, DateTime? updatedAt = null)
    {
        var now = updatedAt ?? AuditInfo.CreatedAt;
        var queryKey = WebPriceQueryKeyNormalizer.Instance.Normalize(query);
        var queryResult = AddQueryResult(query, queryKey, now);

        return AddItem(queryResult.Id, rowNumber, productId, updatedAt);
    }

    /// <summary>
    /// Возвращает существующий или добавляет новый результат уникального поискового запроса внутри WebPrices-задачи.
    /// </summary>
    public WebPriceQueryResult GetOrAddQueryResult(
        string query,
        string queryKey,
        DateTime createdAt)
    {
        return AddQueryResult(query, queryKey, createdAt);
    }

    /// <summary>
    /// Добавляет результат уникального поискового запроса внутри WebPrices-задачи.
    /// </summary>
    public WebPriceQueryResult AddQueryResult(
        string query,
        string queryKey,
        DateTime createdAt)
    {
        EnsureNotTerminal();

        var existing = _queryResults.FirstOrDefault(x =>
            string.Equals(x.QueryKey, queryKey, StringComparison.Ordinal));
        if (existing is not null)
            return existing;

        var queryResult = WebPriceQueryResult.Create(Id, query, queryKey, MaxLinks, SearchMode, createdAt);
        _queryResults.Add(queryResult);
        AuditInfo.Touch(AuditInfo.CreatedBy, createdAt);

        return queryResult;
    }

    /// <summary>
    /// Добавляет позицию из исходного Excel-файла в задачу обработки и связывает ее с результатом запроса.
    /// </summary>
    public WebPriceJobItem AddItem(
        Guid queryResultId,
        int rowNumber,
        string productId,
        DateTime? updatedAt = null)
    {
        EnsureNotTerminal();

        var queryResult = _queryResults.FirstOrDefault(x => x.Id == queryResultId);
        if (queryResult is null)
            throw new DomainException("Query result does not belong to web price job.");

        var item = WebPriceJobItem.Create(Id, queryResultId, rowNumber, productId);
        if (queryResult.Status is not WebPriceItemStatus.Pending)
            ApplyQueryResultSnapshot(item, queryResult);

        _items.Add(item);

        if (updatedAt is not null)
            AuditInfo.Touch(AuditInfo.CreatedBy, updatedAt.Value);

        return item;
    }

    /// <summary>
    /// Синхронизирует статусы всех строк, связанных с указанным результатом запроса.
    /// </summary>
    public void SyncItemsFromQueryResult(Guid queryResultId)
    {
        var queryResult = _queryResults.FirstOrDefault(x => x.Id == queryResultId)
                          ?? throw new DomainException("Query result does not belong to web price job.");

        foreach (var item in _items.Where(x => x.QueryResultId == queryResultId))
            ApplyQueryResultSnapshot(item, queryResult);
    }

    /// <summary>
    /// Переводит задачу в обработку.
    /// </summary>
    public void Start(DateTime now)
    {
        if (IsTerminal)
            return;

        Status = WebPriceJobStatus.Running;
        StartedAt ??= now;
        LastError = string.Empty;
        AuditInfo.Touch(AuditInfo.CreatedBy, now);
    }

    /// <summary>
    /// Завершает задачу и сохраняет ссылку на итоговый файл.
    /// </summary>
    public void Complete(string resultObjectName, DateTime finishedAt)
    {
        if (string.IsNullOrWhiteSpace(resultObjectName))
            throw new DomainException("Result object name is required.");

        if (!CanBeCompleted)
            throw new DomainException("Cannot complete web price job until all items are processed.");

        ResultObjectName = resultObjectName;
        Status = HasFailedItems ? WebPriceJobStatus.CompletedWithErrors : WebPriceJobStatus.Completed;
        FinishedAt = finishedAt;
        AuditInfo.Touch(AuditInfo.CreatedBy, finishedAt);
    }

    /// <summary>
    /// Переводит задачу в ошибочный статус.
    /// </summary>
    public void Fail(string error, DateTime finishedAt)
    {
        Status = WebPriceJobStatus.Failed;
        LastError = error;
        FinishedAt = finishedAt;
        AuditInfo.Touch(AuditInfo.CreatedBy, finishedAt);
    }

    /// <summary>
    /// Отменяет задачу и все еще незавершенные позиции.
    /// </summary>
    public void Cancel(DateTime cancelledAt)
    {
        if (IsTerminal)
            return;

        Status = WebPriceJobStatus.Cancelled;
        CancelledAt = cancelledAt;
        FinishedAt = cancelledAt;
        AuditInfo.Touch(AuditInfo.CreatedBy, cancelledAt);

        foreach (var item in _items.Where(x => x.CanBeCancelled))
            item.Cancel(cancelledAt);

        foreach (var queryResult in _queryResults.Where(x => x.CanBeCancelled))
            queryResult.Cancel(cancelledAt);
    }

    /// <summary>
    /// Возвращает отмененную или ошибочную задачу в очередь для повторной обработки.
    /// </summary>
    public void Resume(DateTime now)
    {
        if (Status is not WebPriceJobStatus.Failed and not WebPriceJobStatus.Cancelled)
            return;

        Status = WebPriceJobStatus.Queued;
        FinishedAt = null;
        CancelledAt = null;
        LastError = string.Empty;
        AuditInfo.Touch(AuditInfo.CreatedBy, now);

        foreach (var queryResult in _queryResults.Where(x => x.ShouldResetOnResume))
        {
            queryResult.Reset();
            SyncItemsFromQueryResult(queryResult.Id);
        }
    }

    /// <summary>
    /// Показывает, находится ли задача в конечном статусе.
    /// </summary>
    public bool IsTerminal =>
        IsTerminalStatus(Status);

    /// <summary>
    /// Проверяет, является ли статус задачи конечным.
    /// </summary>
    public static bool IsTerminalStatus(WebPriceJobStatus status)
    {
        return status is WebPriceJobStatus.Completed
            or WebPriceJobStatus.CompletedWithErrors
            or WebPriceJobStatus.Failed
            or WebPriceJobStatus.Cancelled;
    }

    /// <summary>
    /// Возвращает имя итогового файла, если задача завершена и результат готов к скачиванию.
    /// </summary>
    public string GetReadyResultObjectName()
    {
        if (Status is not WebPriceJobStatus.Completed and not WebPriceJobStatus.CompletedWithErrors)
            throw new DomainException("Web price job is not completed.");

        if (string.IsNullOrWhiteSpace(ResultObjectName))
            throw new DomainException("Web price job result file is not ready.");

        return ResultObjectName;
    }

    private static void ApplyQueryResultSnapshot(WebPriceJobItem item, WebPriceQueryResult queryResult)
    {
        if (item.QueryResultId != queryResult.Id)
            throw new DomainException("Query result does not match job item.");

        item.ApplyProcessingSnapshot(
            queryResult.Status,
            queryResult.Error,
            GetSnapshotStartedAt(queryResult),
            queryResult.CompletedAt);
    }

    private static DateTime? GetSnapshotStartedAt(WebPriceQueryResult queryResult)
    {
        return queryResult.Status is WebPriceItemStatus.Pending
            ? null
            : queryResult.SubmittedAt
              ?? queryResult.LastPolledAt
              ?? queryResult.CompletedAt
              ?? queryResult.CreatedAt;
    }

    private void EnsureNotTerminal()
    {
        if (IsTerminal)
            throw new DomainException("Cannot change completed web price job.");
    }
}
