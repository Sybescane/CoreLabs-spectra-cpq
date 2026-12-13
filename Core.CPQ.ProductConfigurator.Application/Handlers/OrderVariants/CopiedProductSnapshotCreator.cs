using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Application.Services.ProductPriceSnapshots;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderVariants;

internal sealed class CopiedProductSnapshotCreator(
    IProductTemplateRepository productTemplateRepository,
    IProductPriceSnapshotService productPriceSnapshotService)
{
    // TODO: вынести в доменную логику
    public async Task CreateAsync(
        RequestContext context,
        OrderVariantCopy variantCopy,
        CancellationToken ct)
    {
        if (variantCopy.Products.Count == 0)
            return;

        var templateIds = variantCopy.Products
            .Select(x => x.ProductTemplateId)
            .Distinct()
            .ToArray();

        var templates = await productTemplateRepository.GetByIdsAsync(templateIds, ct);
        var templatesById = templates.ToDictionary(x => x.Id);
        var fieldsByProductId = variantCopy.FieldValues
            .GroupBy(x => x.OwnerId)
            .ToDictionary(x => x.Key, x => (IReadOnlyCollection<FieldValue>)x.ToList());

        foreach (var product in variantCopy.Products)
        {
            if (!templatesById.TryGetValue(product.ProductTemplateId, out var template))
                continue;

            var fields = fieldsByProductId.GetValueOrDefault(product.Id) ?? [];

            await productPriceSnapshotService.CreateInitialSnapshotAsync(
                context,
                product,
                template,
                fields,
                ct);
        }
    }
}
