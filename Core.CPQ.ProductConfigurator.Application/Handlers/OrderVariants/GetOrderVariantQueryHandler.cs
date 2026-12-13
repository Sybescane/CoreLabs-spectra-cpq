using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Dto.OrderVariants;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Application.Queries.OrderVariants;
using Core.CPQ.ProductConfigurator.Application.Security;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderVariants;

internal sealed class GetOrderVariantQueryHandler(
    IOrderRepository orderRepository,
    IOrderVariantRepository variantRepository,
    IProductRepository productRepository,
    OrderVariantResponseBuilder responseBuilder)
    : IQueryHandler<GetOrderVariantQuery, OrderVariantResponse>
{
    public async Task<OrderVariantResponse> Handle(GetOrderVariantQuery query, CancellationToken ct = default)
    {
        var companyId = query.Company.CompanyId;

        var order = await orderRepository.GetByIdAsync(query.OrderId, ct)
                    ?? throw new NotFoundException<Order>(query.OrderId);
        OwnershipGuard.EnsureCompany(order.CompanyId, companyId);

        var variant = await variantRepository.GetByIdAsync(query.VariantId, ct)
            ?? throw new NotFoundException<OrderVariant>(query.VariantId);
        OwnershipGuard.EnsureCompany(variant.CompanyId, companyId);
        OwnershipGuard.EnsureVariantBelongsToOrder(variant, query.OrderId);

        var products = await productRepository.GetByVariantIdAsync(variant.Id, ct);

        return await responseBuilder.BuildAsync(variant, products, companyId, ct);
    }
}
