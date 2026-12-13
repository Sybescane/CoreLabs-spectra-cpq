using Core.CPQ.Framework.Common;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Domain.Jobs;

/// <summary>
/// Хранит состояние внешнего отложенного поискового запроса для строки задачи.
/// </summary>
public sealed class WebPriceSearchRequest : DomainEntity
{
    private const string EmptyLinksJson = "[]";

    private WebPriceSearchRequest()
    {
    }

    /// <summary>
    /// Идентификатор WebPrices-задачи.
    /// </summary>
    public Guid JobId { get; private set; }

    /// <summary>
    /// Идентификатор строки WebPrices-задачи.
    /// </summary>
    public Guid JobItemId { get; private set; }

    /// <summary>
    /// Текущий статус обработки.
    /// </summary>
    public WebPriceSearchRequestStatus Status { get; private set; }

    /// <summary>
    /// Поисковый запрос, сформированный для строки товара.
    /// </summary>
    public string Query { get; private set; } = string.Empty;

    /// <summary>
    /// Максимальное количество ссылок поисковой выдачи для анализа по одной строке.
    /// </summary>
    public int MaxLinks { get; private set; }

    /// <summary>
    /// Идентификатор внешней deferred-операции поиска.
    /// </summary>
    public string OperationId { get; private set; } = string.Empty;

    /// <summary>
    /// Дата и время создания записи.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Дата и время отправки внешнего поискового запроса.
    /// </summary>
    public DateTime? SubmittedAt { get; private set; }

    /// <summary>
    /// Дата и время последнего опроса внешней операции.
    /// </summary>
    public DateTime? LastPolledAt { get; private set; }

    /// <summary>
    /// Дата и время следующего запланированного опроса.
    /// </summary>
    public DateTime? NextPollAt { get; private set; }

    /// <summary>
    /// Дата и время завершения обработки.
    /// </summary>
    public DateTime? FinishedAt { get; private set; }

    /// <summary>
    /// Количество опросов или retry-попыток deferred search request.
    /// </summary>
    public int PollAttempts { get; private set; }

    /// <summary>
    /// JSON со ссылками поисковой выдачи.
    /// </summary>
    public string LinksJson { get; private set; } = EmptyLinksJson;

    /// <summary>
    /// Диагностическое сообщение об ошибке или причине отсутствия цены.
    /// </summary>
    public string Error { get; private set; } = string.Empty;

    /// <summary>
    /// Создает доменную сущность WebPrices с проверкой инвариантов.
    /// </summary>
    public static WebPriceSearchRequest Create(
        Guid jobId,
        Guid jobItemId,
        string query,
        int maxLinks,
        DateTime createdAt,
        Guid? id = null)
    {
        if (jobId == Guid.Empty)
            throw new DomainException("JobId is required.");

        if (jobItemId == Guid.Empty)
            throw new DomainException("JobItemId is required.");

        if (id == Guid.Empty)
            throw new DomainException("Search request id is required.");

        if (string.IsNullOrWhiteSpace(query))
            throw new DomainException("Query is required.");

        if (maxLinks <= 0)
            throw new DomainException("MaxLinks must be greater than zero.");

        return new WebPriceSearchRequest
        {
            Id = id ?? Guid.NewGuid(),
            JobId = jobId,
            JobItemId = jobItemId,
            Status = WebPriceSearchRequestStatus.Created,
            Query = query,
            MaxLinks = maxLinks,
            CreatedAt = createdAt
        };
    }

    /// <summary>
    /// Выполняет операцию Mark Submitted.
    /// </summary>
    public void MarkSubmitted(
        string operationId,
        DateTime submittedAt,
        DateTime nextPollAt)
    {
        if (Status is not WebPriceSearchRequestStatus.Created)
            throw new DomainException("Only created search request can be submitted.");

        if (string.IsNullOrWhiteSpace(operationId))
            throw new DomainException("OperationId is required.");

        if (nextPollAt <= submittedAt)
            throw new DomainException("NextPollAt must be greater than submitted time.");

        OperationId = operationId.Trim();
        Status = WebPriceSearchRequestStatus.Waiting;
        SubmittedAt = submittedAt;
        NextPollAt = nextPollAt;
        Error = string.Empty;
    }

    /// <summary>
    /// Выполняет операцию Schedule Submission Retry в WebPrices.
    /// </summary>
    public void ScheduleSubmissionRetry(
        string error,
        DateTime attemptedAt,
        DateTime retryAt)
    {
        if (Status is not WebPriceSearchRequestStatus.Created)
            throw new DomainException("Only created search request can be scheduled for submission retry.");

        if (retryAt <= attemptedAt)
            throw new DomainException("RetryAt must be greater than attempt time.");

        LastPolledAt = attemptedAt;
        NextPollAt = retryAt;
        PollAttempts++;
        Error = error ?? string.Empty;
    }

    /// <summary>
    /// Выполняет операцию Mark Still Running.
    /// </summary>
    public void MarkStillRunning(DateTime polledAt, DateTime nextPollAt)
    {
        EnsureWaiting();

        if (nextPollAt <= polledAt)
            throw new DomainException("NextPollAt must be greater than poll time.");

        LastPolledAt = polledAt;
        NextPollAt = nextPollAt;
        PollAttempts++;
        Error = string.Empty;
    }

    /// <summary>
    /// Выполняет операцию Mark Completed.
    /// </summary>
    public void MarkCompleted(string linksJson, DateTime completedAt)
    {
        EnsureWaiting();

        LinksJson = string.IsNullOrWhiteSpace(linksJson) ? EmptyLinksJson : linksJson;
        Status = WebPriceSearchRequestStatus.Completed;
        LastPolledAt = completedAt;
        NextPollAt = null;
        FinishedAt = completedAt;
        PollAttempts++;
        Error = string.Empty;
    }

    /// <summary>
    /// Выполняет операцию Mark Failed.
    /// </summary>
    public void MarkFailed(string error, DateTime failedAt)
    {
        if (Status is WebPriceSearchRequestStatus.Completed or WebPriceSearchRequestStatus.Cancelled)
            return;

        Status = WebPriceSearchRequestStatus.Failed;
        Error = error ?? string.Empty;
        LastPolledAt ??= failedAt;
        NextPollAt = null;
        FinishedAt = failedAt;
    }

    /// <summary>
    /// Отменяет WebPrices-задачу или search request.
    /// </summary>
    public void Cancel(DateTime cancelledAt)
    {
        if (Status is WebPriceSearchRequestStatus.Completed
            or WebPriceSearchRequestStatus.Failed
            or WebPriceSearchRequestStatus.Cancelled)
            return;

        Status = WebPriceSearchRequestStatus.Cancelled;
        NextPollAt = null;
        FinishedAt = cancelledAt;
    }

    /// <summary>
    /// Выполняет операцию Can Be Polled.
    /// </summary>
    public bool CanBePolled(DateTime now)
    {
        return Status == WebPriceSearchRequestStatus.Waiting
            && NextPollAt is not null
            && NextPollAt <= now;
    }

    /// <summary>
    /// Показывает, что локальный запрос еще не был отправлен внешнему поисковому API.
    /// </summary>
    public bool RequiresSubmission => Status is WebPriceSearchRequestStatus.Created;

    /// <summary>
    /// Показывает, что поисковая выдача уже сохранена локально.
    /// </summary>
    public bool HasCompletedResult => Status is WebPriceSearchRequestStatus.Completed;

    private void EnsureWaiting()
    {
        if (Status is not WebPriceSearchRequestStatus.Waiting)
            throw new DomainException("Only waiting search request can be polled.");

        if (string.IsNullOrWhiteSpace(OperationId))
            throw new DomainException("OperationId is required.");
    }
}
