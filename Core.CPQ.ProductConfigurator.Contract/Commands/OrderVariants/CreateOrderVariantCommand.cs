using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.OrderVariants;

public sealed record CreateOrderVariantCommand(
    CompanyContext Company,
    Guid OrderId)
    : ICommand<Guid>;
