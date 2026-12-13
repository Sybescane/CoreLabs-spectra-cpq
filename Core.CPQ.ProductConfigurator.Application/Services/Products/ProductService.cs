using System.ComponentModel.DataAnnotations;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Application.Dto.Products;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;
using Core.CPQ.ProductConfigurator.Contract.Dto.Products;
using Core.CPQ.ProductConfigurator.Application.Helpers;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;
using Core.CPQ.ProductConfigurator.Domain.Products.Dependencies;
using Core.CPQ.ProductConfigurator.Domain.Products.Formulas;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;
using Core.CPQ.ProductConfigurator.Application.Services.ProductPriceSnapshots;
using Core.CPQ.ProductConfigurator.Application.Services.ProductTemplates;
using Core.CPQ.ProductConfigurator.Application.Security;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.ProductConfigurator.Application.Services.Products;

internal class ProductService(
    IProductRepository productRepository,
    IOrderRepository orderRepository,
    IOrderVariantRepository orderVariantRepository,
    IProductTemplateRepository productTemplateRepository,
    IFieldValueRepository fieldValueRepository,
    IProductPriceSnapshotRepository productPriceSnapshotRepository,
    IProductPriceSnapshotService productPriceSnapshotService,
    IProductConfiguratorUnitOfWork unitOfWork,
    ProductPriceCalculator priceCalculator,
    ProductPricingContextFactory pricingContextFactory,
    DependencyQuantityCalculator dependencyQuantityCalculator,
    FieldConfigValidatorRegistry fieldConfigValidatorRegistry,
    ILogger<ProductService> logger)
    : IProductService
{
    public async Task<Guid> AddProduct(
        RequestContext context,
        Guid orderId,
        Guid variantId,
        AddProductRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        var companyId = context.CompanyId;
        var membershipId = context.MembershipId;

        logger.LogInformation(
            "AddProduct: orderId={OrderId}, variantId={VariantId}, templateId={TemplateId}, companyId={CompanyId}",
            orderId, variantId, request.ProductTemplateId, companyId);

        var order = await GetOrderForCompanyAsync(context.Company, orderId, ct);
        _ = await GetVariantForOrderAsync(context.Company, order.Id, variantId, ct);

        var template = await productTemplateRepository.GetFull(request.ProductTemplateId, ct)
                       ?? throw new NotFoundException<ProductTemplate>(request.ProductTemplateId);

        if (template.CompanyId != companyId)
            throw new ForbiddenAccessException();

        var product = Product.Create(
            companyId,
            order.Id,
            variantId,
            template.Id,
            quantity: 1,
            membershipId);

        await productRepository.AddAsync(product, ct);

        var fieldValues = FieldValueFactory.CreateDefaultValues(product, template.Fields).ToArray();

        await fieldValueRepository.AddRangeAsync(fieldValues, ct);
        await productPriceSnapshotService.CreateInitialSnapshotAsync(context, product, template, fieldValues, ct);
        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "AddProduct: productId={ProductId} added to orderId={OrderId}",
            product.Id, orderId);

        return product.Id;
    }

    public async Task<List<OrderProductWithSchemaResponse>> GetProductsByOrderId(
        CompanyContext company,
        Guid orderId,
        CancellationToken ct = default)
    {
        var companyId = company.CompanyId;

        var order = await GetOrderForCompanyAsync(company, orderId, ct);

        var products = await productRepository.GetByOrderIdAsync(order.Id, ct);
        if (products.Count == 0)
            return [];

        return await BuildProductsResponse(products, companyId, ct);
    }

    public async Task RemoveProduct(
        CompanyContext company,
        Guid orderId,
        Guid variantId,
        Guid productId,
        CancellationToken ct = default)
    {
        var companyId = company.CompanyId;

        logger.LogInformation(
            "RemoveProduct: orderId={OrderId}, variantId={VariantId}, productId={ProductId}, companyId={CompanyId}",
            orderId, variantId, productId, companyId);

        var order = await GetOrderForCompanyAsync(company, orderId, ct);
        _ = await GetVariantForOrderAsync(company, order.Id, variantId, ct);

        var product = await productRepository.GetDomainByIdAsync(productId, ct)
                      ?? throw new NotFoundException<Product>(productId);
        OwnershipGuard.EnsureCompany(product.CompanyId, companyId);

        OwnershipGuard.EnsureProductBelongsToOrderVariant(product, order.Id, variantId);

        await fieldValueRepository.DeleteByOwner(
            FieldValueOwnerType.Product,
            product.Id,
            companyId,
            ct);

        await productRepository.DeleteAsync(product.Id, ct);
        await unitOfWork.SaveChangesAsync(ct);
    }

    public async Task<List<OrderProductWithSchemaResponse>> GetProductsByVariantId(
        CompanyContext company,
        Guid orderId,
        Guid variantId,
        CancellationToken ct = default)
    {
        var companyId = company.CompanyId;

        var order = await GetOrderForCompanyAsync(company, orderId, ct);
        _ = await GetVariantForOrderAsync(company, order.Id, variantId, ct);

        var products = await productRepository.GetByOrderAndVariantAsync(order.Id, variantId, ct);
        if (products.Count == 0)
            return [];

        return await BuildProductsResponse(products, companyId, ct);
    }

    public async Task<OrderProductWithSchemaResponse> GetProductById(
        CompanyContext company,
        Guid productId,
        CancellationToken ct = default)
    {
        var companyId = company.CompanyId;

        var product = await productRepository.GetByIdAsync(productId, ct)
                      ?? throw new NotFoundException<Product>(productId);
        OwnershipGuard.EnsureCompany(product.CompanyId, companyId);

        var result = await BuildProductsResponse([product], companyId, ct);
        return result[0];
    }

    public async Task UpdateField(
        RequestContext context,
        Guid productId,
        Guid fieldId,
        object? rawValue,
        CancellationToken ct = default)
    {
        var companyId = context.CompanyId;

        logger.LogInformation(
            "UpdateProductField: productId={ProductId}, fieldId={FieldId}, companyId={CompanyId}",
            productId, fieldId, companyId);

        var product = await productRepository.GetByIdAsync(productId, ct)
                      ?? throw new NotFoundException<Product>(productId);
        OwnershipGuard.EnsureCompany(product.CompanyId, companyId);

        var template = await productTemplateRepository.GetFull(product.ProductTemplateId, ct)
                       ?? throw new InvalidOperationException($"Template {product.ProductTemplateId} not found");

        var field = template.Fields.FirstOrDefault(f => f.Id == fieldId)
                    ?? throw new ValidationException($"Field '{fieldId}' not found in product template");

        var value = rawValue.Normalize();

        var validator = fieldConfigValidatorRegistry.GetValue(field.Type);

        var errors = new List<string>();
        await validator.Validate(field, value, field.Key, errors);

        if (errors.Count != 0)
            throw new ValidationException(string.Join(", ", errors));

        var fieldValue = await fieldValueRepository.GetSingle(
                             FieldValueOwnerType.Product,
                             product.Id,
                             fieldId,
                             companyId,
                             ct)
                         ?? throw new InvalidOperationException("Field value not found");

        fieldValue.SetValue(value);

        var membershipId = context.MembershipId;

        product.Touch(membershipId);

        fieldValueRepository.Update(fieldValue);
        productRepository.Update(product);
        await MarkPriceSnapshotStale(product.Id, membershipId, ct);

        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "UpdateProductField: productId={ProductId}, fieldId={FieldId} updated",
            productId, fieldId);
    }

    public async Task UpdateQuantity(
        RequestContext context,
        Guid productId,
        int quantity,
        CancellationToken ct = default)
    {
        var companyId = context.CompanyId;

        logger.LogInformation(
            "UpdateProductQuantity: productId={ProductId}, quantity={Quantity}, companyId={CompanyId}",
            productId, quantity, companyId);

        if (quantity <= 0)
            throw new ValidationException("Quantity must be greater than zero");

        var product = await productRepository.GetDomainByIdAsync(productId, ct)
                      ?? throw new NotFoundException<Product>(productId);
        OwnershipGuard.EnsureCompany(product.CompanyId, companyId);

        product.ChangeQuantity(quantity);

        var membershipId = context.MembershipId;

        product.Touch(membershipId);

        await productRepository.UpdateAsync(product, ct);
        await MarkPriceSnapshotStale(product.Id, membershipId, ct);

        await unitOfWork.SaveChangesAsync(ct);

        logger.LogInformation(
            "UpdateProductQuantity: productId={ProductId} quantity set to {Quantity}",
            productId, quantity);
    }

    private async Task<List<OrderProductWithSchemaResponse>> BuildProductsResponse(
        List<Product> products,
        Guid companyId,
        CancellationToken ct)
    {
        var templateIds = products
            .Select(p => p.ProductTemplateId)
            .Distinct()
            .ToArray();

        var baseTemplates = await productTemplateRepository.GetByIdsAsync(templateIds, ct);

        var dependencyTargetIds = baseTemplates
            .Where(t => t.DependencyRules?.Count > 0)
            .SelectMany(t => t.DependencyRules!)
            .Select(r => r.TargetProductTemplateId)
            .Distinct()
            .Except(templateIds)
            .ToArray();

        if (dependencyTargetIds.Length > 0)
        {
            var dependencyTemplates = await productTemplateRepository.GetByIdsAsync(dependencyTargetIds, ct);
            baseTemplates.AddRange(dependencyTemplates);
        }

        var templatesDict = baseTemplates.ToDictionary(t => t.Id);

        var productIds = products.Select(x => x.Id).ToList();

        var fieldValues = await fieldValueRepository.GetByOwners(
            FieldValueOwnerType.Product,
            productIds,
            companyId,
            ct);

        var fieldValuesByProduct = fieldValues
            .GroupBy(x => x.OwnerId)
            .ToDictionary(x => x.Key, x => x.ToList());

        var activeSnapshots = await productPriceSnapshotRepository.GetActiveByProductIdsAsync(productIds, ct);

        var result = new List<OrderProductWithSchemaResponse>(products.Count);

        foreach (var product in products)
        {
            var template = templatesDict[product.ProductTemplateId];
            var fields = fieldValuesByProduct.GetValueOrDefault(product.Id) ?? [];
            var context = pricingContextFactory.Create(template, product, fields);

            var price = priceCalculator.TryCalculate(context);
            var priceResponse = activeSnapshots.TryGetValue(product.Id, out var snapshot)
                ? snapshot.ToPriceResponse()
                : price.ToResponse();

            var related = BuildRelatedProducts(template, context, templatesDict);

            var data = template.Fields
                .Select(field =>
                {
                    var fv = fields.FirstOrDefault(x => x.FieldId == field.Id);

                    return new FieldDataResponse
                    {
                        FieldId = field.Id,
                        Value = fv?.GetValue()
                    };
                })
                .ToList();

            result.Add(new OrderProductWithSchemaResponse
            {
                Id = product.Id,
                Quantity = product.Quantity,
                Template = ProductTemplateResponseMapper.ToResponse(template),
                Price = priceResponse,
                Data = data,
                RelatedProducts = related
            });
        }

        return result;
    }

    private async Task<Order> GetOrderForCompanyAsync(
        CompanyContext company,
        Guid orderId,
        CancellationToken ct)
    {
        var order = await orderRepository.GetByIdAsync(orderId, ct)
                    ?? throw new NotFoundException<Order>(orderId);

        OwnershipGuard.EnsureCompany(order.CompanyId, company.CompanyId);

        return order;
    }

    private async Task<OrderVariant> GetVariantForOrderAsync(
        CompanyContext company,
        Guid orderId,
        Guid variantId,
        CancellationToken ct)
    {
        var variant = await orderVariantRepository.GetByIdAsync(variantId, ct)
                      ?? throw new NotFoundException<OrderVariant>(variantId);

        OwnershipGuard.EnsureCompany(variant.CompanyId, company.CompanyId);
        OwnershipGuard.EnsureVariantBelongsToOrder(variant, orderId);

        return variant;
    }

    private async Task MarkPriceSnapshotStale(
        Guid productId,
        Guid membershipId,
        CancellationToken ct)
    {
        var activeSnapshot = await productPriceSnapshotRepository.GetActiveByProductIdAsync(productId, ct);

        if (activeSnapshot is null ||
            activeSnapshot.Status == ProductPriceSnapshotStatus.Stale)
        {
            return;
        }

        activeSnapshot.MarkStale(membershipId);
        productPriceSnapshotRepository.Update(activeSnapshot);
    }

    private List<RelatedOrderProductResponse> BuildRelatedProducts(
        ProductTemplate template,
        PricingCalculationContext baseContext,
        IReadOnlyDictionary<Guid, ProductTemplate> templatesDict)
    {
        if (template.DependencyRules.Count == 0)
            return [];

        var result = new List<RelatedOrderProductResponse>();

        foreach (var rule in template.DependencyRules)
        {
            if (!templatesDict.TryGetValue(rule.TargetProductTemplateId, out var targetTemplate))
                continue;

            if (!string.IsNullOrWhiteSpace(rule.ConditionFormula))
            {
                var cond = dependencyQuantityCalculator.EvaluateCondition(rule, baseContext.FormulaVariables);
                if (!cond.IsSuccess || cond.Quantity <= 0)
                    continue;
            }

            var qty = dependencyQuantityCalculator.EvaluateQuantity(rule, baseContext.FormulaVariables);
            if (!qty.IsSuccess || qty.Quantity <= 0)
                continue;

            var relatedContext = new PricingCalculationContext(
                targetTemplate.Pricing,
                qty.Quantity,
                FormulaVariables.Empty);

            var price = priceCalculator.TryCalculate(relatedContext);

            result.Add(new RelatedOrderProductResponse
            {
                RuleId = rule.Id,
                Template = ProductTemplateResponseMapper.ToResponse(targetTemplate),
                Quantity = qty.Quantity,
                Price = price.ToResponse()
            });
        }

        return result;
    }

}
