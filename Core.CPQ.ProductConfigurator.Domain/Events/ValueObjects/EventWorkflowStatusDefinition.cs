namespace Core.CPQ.ProductConfigurator.Domain.Events.ValueObjects;

/// <summary>
/// Определяет статус рабочего процесса при создании шаблона события.
/// </summary>
public sealed record EventWorkflowStatusDefinition
{
    /// <summary>
    /// Инициализирует определение статуса рабочего процесса.
    /// </summary>
    /// <param name="name">Название статуса.</param>
    /// <param name="color">Цвет статуса.</param>
    /// <param name="isStarted">Признак начального статуса.</param>
    /// <param name="isFinal">Признак конечного статуса.</param>
    /// <param name="transitions">Названия статусов, в которые разрешён переход.</param>
    public EventWorkflowStatusDefinition(
        string name,
        string color,
        bool isStarted,
        bool isFinal,
        IReadOnlyCollection<string> transitions)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Status name is empty", nameof(name));

        if (string.IsNullOrWhiteSpace(color))
            throw new ArgumentException("Status color is empty", nameof(color));

        Name = name.Trim();
        Color = color.Trim();
        IsStarted = isStarted;
        IsFinal = isFinal;
        Transitions = transitions?.ToArray()
                      ?? throw new ArgumentNullException(nameof(transitions));
    }

    /// <summary>Название статуса.</summary>
    public string Name { get; }

    /// <summary>Цвет статуса.</summary>
    public string Color { get; }

    /// <summary>Признак начального статуса.</summary>
    public bool IsStarted { get; }

    /// <summary>Признак конечного статуса.</summary>
    public bool IsFinal { get; }

    /// <summary>Названия статусов, в которые разрешён переход.</summary>
    public IReadOnlyCollection<string> Transitions { get; }
}
