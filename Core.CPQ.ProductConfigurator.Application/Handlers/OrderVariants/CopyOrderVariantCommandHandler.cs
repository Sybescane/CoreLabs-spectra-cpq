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

internal sealed class CopyOrderVariantCommandHandler(
    IOrderRepository orderRepository,
    IOrderVariantRepository variantRepository,
    IProductRepository productRepository,
    IFieldValueRepository fieldValueRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    CopiedProductSnapshotCreator snapshotCreator,
    ILogger<CopyOrderVariantCommandHandler> logger)
    : ICommandHandler<CopyOrderVariantCommand, Guid>
{
    public async Task<Guid> Handle(CopyOrderVariantCommand command, CancellationToken ct = default)
    {
        var companyId = command.Context.CompanyId;
        var membershipId = command.Context.MembershipId;

        var order = await orderRepository.GetByIdAsync(command.OrderId, ct)
                    ?? throw new NotFoundException<Order>(command.OrderId);
        OwnershipGuard.EnsureCompany(order.CompanyId, companyId);

        var sourceVariant = await variantRepository.GetDomainByIdAsync(command.VariantId, ct)
            ?? throw new NotFoundException<OrderVariant>(command.VariantId);
        OwnershipGuard.EnsureCompany(sourceVariant.CompanyId, companyId);
        OwnershipGuard.EnsureVariantBelongsToOrder(sourceVariant, command.OrderId);

        var products = await productRepository.GetByVariantIdAsync(sourceVariant.Id, ct);

        var fields = products.Count == 0
            ? []
            : await fieldValueRepository.GetByOwners(
                FieldValueOwnerType.Product,
                products.Select(p => p.Id).ToList(),
                companyId,
                ct);

        var variantCopy = sourceVariant.CopyWithProducts(
            products,
            fields,
            membershipId);

        await variantRepository.AddAsync(variantCopy.Variant, ct);
        await productRepository.AddRangeAsync(variantCopy.Products.ToArray(), ct);
        await fieldValueRepository.AddRangeAsync(variantCopy.FieldValues.ToArray(), ct);
        await snapshotCreator.CreateAsync(command.Context, variantCopy, ct);

        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "Variant {VariantId} copied to {NewVariantId}",
            command.VariantId,
            variantCopy.Variant.Id);

        return variantCopy.Variant.Id;
    }
}
