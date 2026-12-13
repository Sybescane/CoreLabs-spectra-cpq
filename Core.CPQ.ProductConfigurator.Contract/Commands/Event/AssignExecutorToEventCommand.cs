using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.Event;

/// <summary>
/// Команда назначения исполнителя событию.
/// </summary>
/// <param name="EventId">Идентификатор события.</param>
/// <param name="ExecutorId">Идентификатор назначаемого исполнителя.</param>
public sealed record AssignExecutorToEventCommand(RequestContext Context, Guid EventId, Guid ExecutorId) : ICommand;
