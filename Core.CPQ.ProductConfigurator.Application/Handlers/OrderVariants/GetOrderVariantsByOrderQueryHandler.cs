using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Dto.OrderVariants;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Application.Queries.OrderVariants;
using Core.CPQ.ProductConfigurator.Application.Security;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderVariants;

internal sealed class GetOrderVariantsByOrderQueryHandler(
    IOrderRepository orderRepository,
    IOrderVariantRepository variantRepository,
    IProductRepository productRepository,
    OrderVariantResponseBuilder responseBuilder)
    : IQueryHandler<GetOrderVariantsByOrderQuery, List<OrderVariantResponse>>
{
    public async Task<List<OrderVariantResponse>> Handle(
        GetOrderVariantsByOrderQuery query,
        CancellationToken ct = default)
    {
        var companyId = query.Company.CompanyId;

        var order = await orderRepository.GetByIdAsync(query.OrderId, ct)
                    ?? throw new NotFoundException<Order>(query.OrderId);
        OwnershipGuard.EnsureCompany(order.CompanyId, companyId);

        var variants = await variantRepository.GetByOrderId(query.OrderId, companyId, ct);

        if (variants.Count == 0)
            return [];

        var allProducts = await productRepository.GetByOrderIdAsync(query.OrderId, ct);
        var result = new List<OrderVariantResponse>();

        foreach (var variant in variants)
        {
            var products = allProducts
                .Where(p => p.VariantId == variant.Id)
                .ToList();

            result.Add(await responseBuilder.BuildAsync(variant, products, companyId, ct));
        }

        return result;
    }
}
