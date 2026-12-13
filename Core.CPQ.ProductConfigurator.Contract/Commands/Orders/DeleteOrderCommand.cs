using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.Orders;

public sealed record DeleteOrderCommand(
    CompanyContext Company,
    Guid OrderId)
    : ICommand;
