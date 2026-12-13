using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.Orders;

public sealed record UpdateOrderFieldCommand(
    CompanyContext Company,
    Guid OrderId,
    Guid FieldId,
    object? Value)
    : ICommand;
