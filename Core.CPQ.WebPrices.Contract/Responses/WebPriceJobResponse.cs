namespace Core.CPQ.WebPrices.Contract.Responses;

/// <summary>
/// DTO ответа WebPrices API.
/// </summary>
public sealed record WebPriceJobResponse
{
    /// <summary>
    /// Идентификатор сущности или сообщения.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// Текущий статус обработки.
    /// </summary>
    public required string Status { get; init; }

    /// <summary>
    /// Оригинальное имя загруженного Excel-файла.
    /// </summary>
    public required string OriginalFileName { get; init; }

    /// <summary>
    /// Пользователь, запустивший WebPrices-задачу.
    /// </summary>
    public required WebPriceJobSubmittedByResponse SubmittedBy { get; init; }

    /// <summary>
    /// Общее количество строк задачи.
    /// </summary>
    public int TotalItems { get; init; }

    /// <summary>
    /// Количество строк, дошедших до терминального статуса.
    /// </summary>
    public int ProcessedItems { get; init; }

    /// <summary>
    /// Количество строк, по которым найдена цена.
    /// </summary>
    public int SuccessItems { get; init; }

    /// <summary>
    /// Количество строк, завершенных без найденной цены или с ошибкой.
    /// </summary>
    public int FailedItems { get; init; }

    /// <summary>
    /// Последняя ошибка задачи.
    /// </summary>
    public string LastError { get; init; } = string.Empty;

    /// <summary>
    /// Дата и время создания записи.
    /// </summary>
    public DateTime CreatedAt { get; init; }

    /// <summary>
    /// Дата и время начала обработки.
    /// </summary>
    public DateTime? StartedAt { get; init; }

    /// <summary>
    /// Дата и время завершения обработки.
    /// </summary>
    public DateTime? FinishedAt { get; init; }
}

/// <summary>
/// DTO ответа WebPrices API.
/// </summary>
public sealed record WebPriceJobSubmittedByResponse
{
    /// <summary>
    /// Идентификатор сущности или сообщения.
    /// </summary>
    public required Guid Id { get; init; }

    /// <summary>
    /// ФИО пользователя, запустившего задачу.
    /// </summary>
    public string Fio { get; init; } = string.Empty;

    /// <summary>
    /// Email пользователя, запустившего задачу.
    /// </summary>
    public string Email { get; init; } = string.Empty;
}
