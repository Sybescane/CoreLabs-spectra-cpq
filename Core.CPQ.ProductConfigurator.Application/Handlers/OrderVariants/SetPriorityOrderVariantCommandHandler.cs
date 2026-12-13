using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Application.Security;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderVariants;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderVariants;

internal sealed class SetPriorityOrderVariantCommandHandler(
    IOrderRepository orderRepository,
    IOrderVariantRepository variantRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ILogger<SetPriorityOrderVariantCommandHandler> logger)
    : ICommandHandler<SetPriorityOrderVariantCommand>
{
    public async Task Handle(SetPriorityOrderVariantCommand command, CancellationToken ct = default)
    {
        var companyId = command.Company.CompanyId;

        var order = await orderRepository.GetByIdAsync(command.OrderId, ct)
                    ?? throw new NotFoundException<Order>(command.OrderId);
        OwnershipGuard.EnsureCompany(order.CompanyId, companyId);

        var targetVariant = await variantRepository.GetDomainByIdAsync(command.VariantId, ct)
            ?? throw new NotFoundException<OrderVariant>(command.VariantId);
        OwnershipGuard.EnsureCompany(targetVariant.CompanyId, companyId);
        OwnershipGuard.EnsureVariantBelongsToOrder(targetVariant, command.OrderId);

        var variants = await variantRepository.GetByOrderId(
            command.OrderId,
            companyId,
            ct);

        OrderVariant.SetPriority(variants, command.VariantId);

        foreach (var variant in variants)
            variantRepository.Update(variant);

        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation("Variant {VariantId} set as priority", command.VariantId);
    }
}
