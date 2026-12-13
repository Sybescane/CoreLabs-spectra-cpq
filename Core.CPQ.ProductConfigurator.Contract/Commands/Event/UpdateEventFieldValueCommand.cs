using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.Event;

public sealed record UpdateEventFieldValueCommand(RequestContext Context, Guid EventId, Guid FieldId, object? Value) : ICommand;
