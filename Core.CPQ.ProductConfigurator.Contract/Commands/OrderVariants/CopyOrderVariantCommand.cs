using CoreLabs.Cqrs;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.ProductConfigurator.Contract.Commands.OrderVariants;

public sealed record CopyOrderVariantCommand(
    RequestContext Context,
    Guid OrderId,
    Guid VariantId)
    : ICommand<Guid>;
