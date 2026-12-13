namespace Core.CPQ.ProductConfigurator.Contract.Dto.Event;

/// <summary>
/// Краткое представление события для календаря.
/// </summary>
public record EventShortResponse
{
    /// <summary>Идентификатор события.</summary>
    public required Guid Id { get; init; }
    /// <summary>Идентификатор шаблона события.</summary>
    public required Guid TemplateId { get; init; }
    /// <summary>Название шаблона события.</summary>
    public required string TemplateName { get; init; }
    /// <summary>Дата и время начала события.</summary>
    public required DateTime StartedAt { get; init; }
    /// <summary>Дата и время окончания события.</summary>
    public required DateTime EndsAt { get; init; }
    /// <summary>Идентификатор исполнителя.</summary>
    public Guid? ExecutorId { get; init; }
    /// <summary>ФИО исполнителя.</summary>
    public string? ExecutorFio { get; init; }
    /// <summary>Текущий статус события.</summary>
    public required EventShortStatusResponse? Status { get; init; }
}

/// <summary>
/// Краткое представление статуса события.
/// </summary>
public record EventShortStatusResponse
{
    /// <summary>Идентификатор статуса.</summary>
    public required Guid Id { get; init; }
    /// <summary>Название статуса.</summary>
    public required string Name { get; init; }
    /// <summary>Цвет статуса.</summary>
    public required string Color { get; init; }
    /// <summary>Признак начального статуса.</summary>
    public bool IsStarted { get; init; }
    /// <summary>Признак конечного статуса.</summary>
    public bool IsFinal { get; init; }
}
