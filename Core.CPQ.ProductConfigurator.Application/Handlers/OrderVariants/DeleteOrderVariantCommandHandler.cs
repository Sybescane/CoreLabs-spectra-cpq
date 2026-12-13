using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Application.Security;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderVariants;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderVariants;

internal sealed class DeleteOrderVariantCommandHandler(
    IOrderRepository orderRepository,
    IOrderVariantRepository variantRepository,
    IProductRepository productRepository,
    IFieldValueRepository fieldValueRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<DeleteOrderVariantCommandHandler> logger)
    : ICommandHandler<DeleteOrderVariantCommand>
{
    public async Task Handle(DeleteOrderVariantCommand command, CancellationToken ct = default)
    {
        var companyId = command.Company.CompanyId;

        var order = await orderRepository.GetByIdAsync(command.OrderId, ct)
                    ?? throw new NotFoundException<Order>(command.OrderId);
        OwnershipGuard.EnsureCompany(order.CompanyId, companyId);

        var variant = await variantRepository.GetByIdAsync(command.VariantId, ct)
            ?? throw new NotFoundException<OrderVariant>(command.VariantId);
        OwnershipGuard.EnsureCompany(variant.CompanyId, companyId);
        OwnershipGuard.EnsureVariantBelongsToOrder(variant, command.OrderId);

        var wasPriority = variant.IsPriority;
        var products = await productRepository.GetByVariantIdAsync(variant.Id, ct);

        foreach (var product in products)
        {
            await fieldValueRepository.DeleteByOwner(
                FieldValueOwnerType.Product,
                product.Id,
                companyId,
                ct);

            productRepository.Delete(product);
        }

        variantRepository.Delete(variant);

        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Variant {VariantId} deleted", command.VariantId);

        if (!wasPriority)
            return;

        var remaining = await variantRepository.GetByOrderId(
            variant.OrderId,
            companyId,
            ct);

        if (remaining.Count == 0)
            return;

        OrderVariant.SetPriority(remaining, remaining.First().Id);

        foreach (var remainingVariant in remaining)
            variantRepository.Update(remainingVariant);

        await unitOfWork.SaveChangesAsync(ct);
    }
}
