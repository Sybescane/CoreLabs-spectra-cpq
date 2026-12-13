using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.Orders;

public sealed record UpdateOrderStatusCommand(
    RequestContext Context,
    Guid OrderId,
    Guid TargetStatusId)
    : ICommand;
