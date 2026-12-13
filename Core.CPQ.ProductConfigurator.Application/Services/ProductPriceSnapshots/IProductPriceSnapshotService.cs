using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductPriceSnapshots;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;
using Core.CPQ.ProductConfigurator.Domain.Products;

namespace Core.CPQ.ProductConfigurator.Application.Services.ProductPriceSnapshots;

public interface IProductPriceSnapshotService
{
    Task<ProductPriceSnapshot?> CreateInitialSnapshotAsync(
        RequestContext context,
        Product product,
        ProductTemplate template,
        IReadOnlyCollection<FieldValue> fieldValues,
        CancellationToken ct = default);

    Task<ProductPriceSnapshotResponse> GetActiveAsync(
        CompanyContext company,
        Guid productId,
        CancellationToken ct = default);

    Task<List<ProductPriceSnapshotResponse>> GetHistoryAsync(
        CompanyContext company,
        Guid productId,
        CancellationToken ct = default);

    Task<ProductPriceSnapshotResponse> RecalculateAsync(
        RequestContext context,
        Guid productId,
        CancellationToken ct = default);

    Task<ProductPriceSnapshotResponse> CreateManualAsync(
        RequestContext context,
        Guid productId,
        CreateManualPriceSnapshotRequest request,
        CancellationToken ct = default);
}
