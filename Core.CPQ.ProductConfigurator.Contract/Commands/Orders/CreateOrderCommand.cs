using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.Orders;

public sealed record CreateOrderCommand(
    RequestContext Context,
    CreateOrderRequest Request)
    : ICommand<Guid>;
