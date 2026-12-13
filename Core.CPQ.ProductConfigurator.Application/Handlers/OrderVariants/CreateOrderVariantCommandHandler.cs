using CoreLabs.Cqrs;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Application.Security;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderVariants;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderVariants;

internal sealed class CreateOrderVariantCommandHandler(
    IOrderRepository orderRepository,
    IOrderVariantRepository variantRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<CreateOrderVariantCommandHandler> logger)
    : ICommandHandler<CreateOrderVariantCommand, Guid>
{
    public async Task<Guid> Handle(CreateOrderVariantCommand command, CancellationToken ct = default)
    {
        var order = await orderRepository.GetByIdAsync(command.OrderId, ct)
                    ?? throw new NotFoundException<Order>(command.OrderId);

        OwnershipGuard.EnsureCompany(order.CompanyId, command.Company.CompanyId);

        var variant = OrderVariant.Create(
            command.Company.CompanyId,
            order.Id);

        await variantRepository.AddAsync(variant, ct);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Variant created for order {OrderId}", command.OrderId);

        return variant.Id;
    }
}
