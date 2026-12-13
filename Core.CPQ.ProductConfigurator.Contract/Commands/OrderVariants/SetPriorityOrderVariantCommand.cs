using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.OrderVariants;

public sealed record SetPriorityOrderVariantCommand(
    CompanyContext Company,
    Guid OrderId,
    Guid VariantId)
    : ICommand;
