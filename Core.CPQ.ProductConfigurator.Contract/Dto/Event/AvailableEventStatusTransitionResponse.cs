namespace Core.CPQ.ProductConfigurator.Contract.Dto.Event;

/// <summary>
/// Доступный переход в статус события.
/// </summary>
public record AvailableEventStatusTransitionResponse
{
    /// <summary>Идентификатор статуса.</summary>
    public required Guid Id { get; init; }
    /// <summary>Название статуса.</summary>
    public required string Name { get; init; }
    /// <summary>Цвет статуса.</summary>
    public required string Color { get; init; }
    /// <summary>Признак конечного статуса.</summary>
    public required bool IsFinal { get; init; }
}
