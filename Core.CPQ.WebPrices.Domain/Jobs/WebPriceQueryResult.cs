using Core.CPQ.Framework.Common;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Domain.Jobs;

/// <summary>
/// Представляет единый результат поиска и извлечения цен для уникального запроса внутри WebPrices-задачи.
/// </summary>
public sealed class WebPriceQueryResult : DomainEntity
{
    private const string EmptyLinksJson = "[]";

    private readonly List<WebPriceJobCandidate> _candidates = [];

    private WebPriceQueryResult()
    {
    }

    /// <summary>
    /// Идентификатор WebPrices-задачи.
    /// </summary>
    public Guid JobId { get; private set; }

    /// <summary>
    /// Исходный поисковый запрос, общий для связанных строк Excel.
    /// </summary>
    public string Query { get; private set; } = string.Empty;

    /// <summary>
    /// Нормализованный ключ запроса для дедупликации строк внутри задачи.
    /// </summary>
    public string QueryKey { get; private set; } = string.Empty;

    /// <summary>
    /// Максимальное количество ссылок поисковой выдачи для анализа.
    /// </summary>
    public int MaxLinks { get; private set; }

    /// <summary>
    /// Режим получения поисковой выдачи.
    /// </summary>
    public WebPriceSearchMode SearchMode { get; private set; }

    /// <summary>
    /// Текущий статус обработки запроса.
    /// </summary>
    public WebPriceItemStatus Status { get; private set; }

    /// <summary>
    /// Диагностическая ошибка или причина отсутствия цены.
    /// </summary>
    public string Error { get; private set; } = string.Empty;

    /// <summary>
    /// JSON со ссылками поисковой выдачи.
    /// </summary>
    public string LinksJson { get; private set; } = EmptyLinksJson;

    /// <summary>
    /// Идентификатор внешней deferred-операции поиска.
    /// </summary>
    public string OperationId { get; private set; } = string.Empty;

    /// <summary>
    /// Дата и время создания результата запроса.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Дата и время отправки deferred-запроса внешнему поисковому API.
    /// </summary>
    public DateTime? SubmittedAt { get; private set; }

    /// <summary>
    /// Дата и время последнего опроса deferred-операции.
    /// </summary>
    public DateTime? LastPolledAt { get; private set; }

    /// <summary>
    /// Дата и время следующего опроса или повторной отправки.
    /// </summary>
    public DateTime? NextPollAt { get; private set; }

    /// <summary>
    /// Дата и время завершения обработки запроса.
    /// </summary>
    public DateTime? CompletedAt { get; private set; }

    /// <summary>
    /// Дата и время, после которых результат считается устаревшим.
    /// </summary>
    public DateTime? ExpiresAt { get; private set; }

    /// <summary>
    /// Количество опросов deferred-операции или retry-попыток submit-а.
    /// </summary>
    public int PollAttempts { get; private set; }

    /// <summary>
    /// Найденные кандидаты цен для запроса.
    /// </summary>
    public IReadOnlyCollection<WebPriceJobCandidate> Candidates => _candidates;

    /// <summary>
    /// Показывает, что результат запроса еще не дошел до конечного статуса.
    /// </summary>
    public bool IsIncomplete =>
        Status is WebPriceItemStatus.Pending
            or WebPriceItemStatus.Processing
            or WebPriceItemStatus.WaitingSearchResult;

    /// <summary>
    /// Показывает, что запрос завершен любым конечным результатом.
    /// </summary>
    public bool IsProcessed => !IsIncomplete;

    /// <summary>
    /// Показывает, что запрос завершен успешным найденным результатом.
    /// </summary>
    public bool IsSuccessful => Status == WebPriceItemStatus.Found;

    /// <summary>
    /// Показывает, что запрос завершен без успешного результата.
    /// </summary>
    public bool IsFailed => IsProcessed && !IsSuccessful;

    /// <summary>
    /// Показывает, что запрос ожидает результат deferred-поиска.
    /// </summary>
    public bool IsWaitingForSearchResult => Status is WebPriceItemStatus.WaitingSearchResult;

    /// <summary>
    /// Показывает, что запрос можно отправить или продолжить в deferred-пайплайне.
    /// </summary>
    public bool CanSubmitOrContinueDeferredSearch()
    {
        return Status is WebPriceItemStatus.Pending
            or WebPriceItemStatus.Processing;
    }

    /// <summary>
    /// Показывает, что запрос можно взять в обработку.
    /// </summary>
    public bool CanBeProcessed()
    {
        return Status is WebPriceItemStatus.Pending
            or WebPriceItemStatus.Processing;
    }

    /// <summary>
    /// Показывает, что незавершенный запрос можно отменить вместе с задачей.
    /// </summary>
    public bool CanBeCancelled => IsIncomplete;

    /// <summary>
    /// Показывает, что запрос нужно сбросить при возобновлении задачи.
    /// </summary>
    public bool ShouldResetOnResume => Status is not WebPriceItemStatus.Found;

    /// <summary>
    /// Создает результат уникального поискового запроса внутри WebPrices-задачи.
    /// </summary>
    public static WebPriceQueryResult Create(
        Guid jobId,
        string query,
        string queryKey,
        int maxLinks,
        WebPriceSearchMode searchMode,
        DateTime createdAt,
        Guid? id = null)
    {
        if (jobId == Guid.Empty)
            throw new DomainException("JobId is required.");

        if (id == Guid.Empty)
            throw new DomainException("Query result id is required.");

        if (string.IsNullOrWhiteSpace(query))
            throw new DomainException("Query is required.");

        if (string.IsNullOrWhiteSpace(queryKey))
            throw new DomainException("QueryKey is required.");

        if (maxLinks <= 0)
            throw new DomainException("MaxLinks must be greater than zero.");

        return new WebPriceQueryResult
        {
            Id = id ?? Guid.NewGuid(),
            JobId = jobId,
            Query = query,
            QueryKey = queryKey,
            MaxLinks = maxLinks,
            SearchMode = searchMode,
            Status = WebPriceItemStatus.Pending,
            CreatedAt = createdAt
        };
    }

    /// <summary>
    /// Переводит запрос в активную обработку.
    /// </summary>
    public void StartProcessing(DateTime now)
    {
        if (!CanBeProcessed())
            throw new DomainException("Web price query result cannot be processed now.");

        Status = WebPriceItemStatus.Processing;
        CompletedAt = null;
        ExpiresAt = null;
        Error = string.Empty;
    }

    /// <summary>
    /// Фиксирует отправку deferred-запроса внешнему поисковому API.
    /// </summary>
    public void MarkSubmitted(
        string operationId,
        DateTime submittedAt,
        DateTime nextPollAt)
    {
        if (Status is not WebPriceItemStatus.Processing)
            throw new DomainException("Only processing query result can be submitted.");

        if (string.IsNullOrWhiteSpace(operationId))
            throw new DomainException("OperationId is required.");

        if (nextPollAt <= submittedAt)
            throw new DomainException("NextPollAt must be greater than submitted time.");

        OperationId = operationId.Trim();
        Status = WebPriceItemStatus.WaitingSearchResult;
        SubmittedAt = submittedAt;
        NextPollAt = nextPollAt;
        Error = string.Empty;
    }

    /// <summary>
    /// Планирует повторную отправку deferred-запроса после retryable ошибки.
    /// </summary>
    public void ScheduleSubmissionRetry(
        string error,
        DateTime attemptedAt,
        DateTime retryAt)
    {
        if (Status is not WebPriceItemStatus.Processing)
            throw new DomainException("Only processing query result can be scheduled for submission retry.");

        if (retryAt <= attemptedAt)
            throw new DomainException("RetryAt must be greater than attempt time.");

        LastPolledAt = attemptedAt;
        NextPollAt = retryAt;
        PollAttempts++;
        Error = error ?? string.Empty;
    }

    /// <summary>
    /// Фиксирует, что deferred-операция еще выполняется, и планирует следующий опрос.
    /// </summary>
    public void MarkStillRunning(DateTime polledAt, DateTime nextPollAt)
    {
        EnsureWaitingForSearchResult();

        if (nextPollAt <= polledAt)
            throw new DomainException("NextPollAt must be greater than poll time.");

        LastPolledAt = polledAt;
        NextPollAt = nextPollAt;
        PollAttempts++;
        Error = string.Empty;
    }

    /// <summary>
    /// Сохраняет найденные ссылки и оставляет запрос готовым к извлечению цен со страниц.
    /// </summary>
    public void MarkLinksReady(string linksJson, DateTime completedAt)
    {
        if (Status is not WebPriceItemStatus.Processing and not WebPriceItemStatus.WaitingSearchResult)
            throw new DomainException("Only processing or waiting query result can receive links.");

        var wasWaitingForSearchResult = Status is WebPriceItemStatus.WaitingSearchResult;

        LinksJson = string.IsNullOrWhiteSpace(linksJson) ? EmptyLinksJson : linksJson;
        Status = WebPriceItemStatus.Processing;
        if (wasWaitingForSearchResult)
        {
            LastPolledAt = completedAt;
            PollAttempts++;
        }

        NextPollAt = null;
        Error = string.Empty;
    }

    /// <summary>
    /// Переводит запрос в активный разбор найденных страниц.
    /// </summary>
    public void StartPageExtraction(DateTime now)
    {
        if (Status is not WebPriceItemStatus.Processing)
            throw new DomainException("Only processing query result can start page extraction.");

        Error = string.Empty;
    }

    /// <summary>
    /// Завершает запрос успешно найденными кандидатами цен.
    /// </summary>
    public void MarkFound(
        IReadOnlyCollection<WebPriceJobCandidate> candidates,
        DateTime completedAt,
        DateTime? expiresAt = null)
    {
        ArgumentNullException.ThrowIfNull(candidates);

        if (candidates.Count == 0)
            throw new DomainException("Price candidates are required.");

        if (candidates.Any(x => x.QueryResultId != Id))
            throw new DomainException("All price candidates must belong to query result.");

        Status = WebPriceItemStatus.Found;
        CompletedAt = completedAt;
        ExpiresAt = expiresAt;
        NextPollAt = null;
        Error = string.Empty;
        _candidates.Clear();
        _candidates.AddRange(candidates);
    }

    /// <summary>
    /// Завершает запрос без ссылок.
    /// </summary>
    public void MarkNoLinks(DateTime completedAt, DateTime? expiresAt = null)
    {
        CompleteWithoutPrice(WebPriceItemStatus.NoLinks, string.Empty, completedAt, expiresAt);
    }

    /// <summary>
    /// Завершает запрос без найденной цены.
    /// </summary>
    public void MarkNoPriceFound(DateTime completedAt, DateTime? expiresAt = null)
    {
        CompleteWithoutPrice(WebPriceItemStatus.NoPriceFound, string.Empty, completedAt, expiresAt);
    }

    /// <summary>
    /// Завершает запрос без найденной цены и сохраняет диагностическую причину.
    /// </summary>
    public void MarkNoPriceFound(string error, DateTime completedAt, DateTime? expiresAt = null)
    {
        CompleteWithoutPrice(WebPriceItemStatus.NoPriceFound, error, completedAt, expiresAt);
    }

    /// <summary>
    /// Завершает запрос ошибкой поискового запроса или парсинга.
    /// </summary>
    public void MarkSearchFailed(string error, DateTime completedAt, DateTime? expiresAt = null)
    {
        CompleteWithoutPrice(WebPriceItemStatus.SearchFailed, error, completedAt, expiresAt);
    }

    /// <summary>
    /// Отменяет обработку запроса.
    /// </summary>
    public void Cancel(DateTime completedAt)
    {
        if (IsProcessed)
            return;

        CompleteWithoutPrice(WebPriceItemStatus.Cancelled, string.Empty, completedAt, expiresAt: null);
    }

    /// <summary>
    /// Возвращает запрос в очередь для повторной обработки.
    /// </summary>
    public void Reset()
    {
        Status = WebPriceItemStatus.Pending;
        Error = string.Empty;
        SubmittedAt = null;
        LastPolledAt = null;
        NextPollAt = null;
        CompletedAt = null;
        ExpiresAt = null;
        OperationId = string.Empty;
        LinksJson = EmptyLinksJson;
        PollAttempts = 0;
        _candidates.Clear();
    }

    /// <summary>
    /// Показывает, истек ли срок актуальности результата на указанное время.
    /// </summary>
    public bool IsExpired(DateTime now)
    {
        return ExpiresAt is not null && now >= ExpiresAt.Value;
    }

    /// <summary>
    /// Показывает, что deferred-запрос можно опрашивать сейчас.
    /// </summary>
    public bool CanBePolled(DateTime now)
    {
        return Status == WebPriceItemStatus.WaitingSearchResult
            && NextPollAt is not null
            && NextPollAt <= now;
    }

    private void CompleteWithoutPrice(
        WebPriceItemStatus status,
        string error,
        DateTime completedAt,
        DateTime? expiresAt)
    {
        Status = status;
        Error = error ?? string.Empty;
        CompletedAt = completedAt;
        ExpiresAt = expiresAt;
        NextPollAt = null;
        _candidates.Clear();
    }

    private void EnsureWaitingForSearchResult()
    {
        if (Status is not WebPriceItemStatus.WaitingSearchResult)
            throw new DomainException("Only query result waiting for search result can be polled.");

        if (string.IsNullOrWhiteSpace(OperationId))
            throw new DomainException("OperationId is required.");
    }
}
