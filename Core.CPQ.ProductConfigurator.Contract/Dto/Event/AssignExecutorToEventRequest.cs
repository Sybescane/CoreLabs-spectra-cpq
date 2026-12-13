namespace Core.CPQ.ProductConfigurator.Contract.Dto.Event;

/// <summary>
/// Запрос на назначение исполнителя событию.
/// </summary>
/// <param name="ExecutorId">Идентификатор назначаемого исполнителя.</param>
public sealed record AssignExecutorToEventRequest(Guid ExecutorId);
