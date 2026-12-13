using Core.CPQ.ProductConfigurator.Application.Dto.OrderVariants;
using Core.CPQ.ProductConfigurator.Application.Dto.Products;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Application.Services.ProductPriceSnapshots;
using Core.CPQ.ProductConfigurator.Application.Services.Products;
using Core.CPQ.ProductConfigurator.Application.Services.ProductTemplates;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;
using Core.CPQ.ProductConfigurator.Domain.Products;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderVariants;

internal sealed class OrderVariantResponseBuilder(
    IFieldValueRepository fieldValueRepository,
    IProductPriceSnapshotRepository productPriceSnapshotRepository,
    IProductTemplateRepository productTemplateRepository,
    OrderVariantPriceCalculator variantPriceCalculator)
{
    // TODO: выпилить нахуй надо будет
    public async Task<OrderVariantResponse> BuildAsync(
        OrderVariant variant,
        List<Product> products,
        Guid companyId,
        CancellationToken ct)
    {
        if (products.Count == 0)
        {
            return new OrderVariantResponse
            {
                Id = variant.Id,
                IsPriority = variant.IsPriority,
                TotalAmount = 0,
                Products = []
            };
        }

        var templateIds = products.Select(p => p.ProductTemplateId).Distinct().ToArray();
        var templates = await productTemplateRepository.GetByIdsAsync(templateIds, ct);

        var fieldValues = await fieldValueRepository.GetByOwners(
            FieldValueOwnerType.Product,
            products.Select(p => p.Id).ToList(),
            companyId,
            ct);

        var pricing = variantPriceCalculator.Calculate(
            variant,
            products,
            templates,
            fieldValues);

        var activeSnapshots = await productPriceSnapshotRepository.GetActiveByProductIdsAsync(
            products.Select(p => p.Id).ToList(),
            ct);

        var mapped = pricing.Products.Select(x => new OrderProductWithSchemaResponse
        {
            Id = x.Product.Id,
            Quantity = x.Product.Quantity,
            Template = ProductTemplateResponseMapper.ToResponse(x.Template),
            Price = activeSnapshots.TryGetValue(x.Product.Id, out var snapshot)
                ? snapshot.ToPriceResponse()
                : x.Price.ToResponse(),
            Data = x.FieldValues.Select(f => new FieldDataResponse
            {
                FieldId = f.FieldId,
                Value = f.GetValue()
            }).ToList()
        }).ToList();

        return new OrderVariantResponse
        {
            Id = pricing.VariantId,
            IsPriority = pricing.IsPriority,
            Products = mapped,
            TotalAmount = mapped.Sum(x => x.Price.TotalPrice ?? 0)
        };
    }
}
