using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Application.Dto.Products;
using Core.CPQ.ProductConfigurator.Contract.Dto.Products;

namespace Core.CPQ.ProductConfigurator.Application.Services.Products;

public interface IProductService
{
    Task<Guid> AddProduct(RequestContext context, Guid orderId, Guid variantId, AddProductRequest request, CancellationToken ct = default);
    Task<List<OrderProductWithSchemaResponse>> GetProductsByOrderId(CompanyContext company, Guid orderId, CancellationToken ct = default);
    Task RemoveProduct(CompanyContext company, Guid orderId, Guid variantId, Guid productId, CancellationToken ct = default);
    Task<OrderProductWithSchemaResponse> GetProductById(CompanyContext company, Guid productId, CancellationToken ct = default);
    Task UpdateField(RequestContext context, Guid productId, Guid fieldId, object? value, CancellationToken ct = default);
    Task UpdateQuantity(RequestContext context, Guid productId, int quantity, CancellationToken ct = default);

    Task<List<OrderProductWithSchemaResponse>> GetProductsByVariantId(
        CompanyContext company,
        Guid orderId,
        Guid variantId,
        CancellationToken ct = default);
}
