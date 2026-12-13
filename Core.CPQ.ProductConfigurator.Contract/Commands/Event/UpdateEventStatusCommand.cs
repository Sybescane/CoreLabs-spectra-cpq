using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.Event;

public record UpdateEventStatusCommand(RequestContext Context, Guid EventId, Guid TargetStatusId): ICommand;
