using System.ComponentModel.DataAnnotations;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductPriceSnapshots;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

namespace Core.CPQ.ProductConfigurator.Application.Services.ProductPriceSnapshots;

internal sealed class ProductPriceSnapshotService(
    IProductPriceSnapshotRepository snapshotRepository,
    IProductRepository productRepository,
    IProductTemplateRepository productTemplateRepository,
    IFieldValueRepository fieldValueRepository,
    IProductConfiguratorUnitOfWork unitOfWork,
    ProductPriceCalculator priceCalculator,
    ProductPricingContextFactory pricingContextFactory)
    : IProductPriceSnapshotService
{
    public async Task<ProductPriceSnapshot?> CreateInitialSnapshotAsync(
        RequestContext requestContext,
        Product product,
        ProductTemplate template,
        IReadOnlyCollection<FieldValue> fieldValues,
        CancellationToken ct = default)
    {
        var membershipId = requestContext.MembershipId;

        var context = pricingContextFactory.Create(template, product, fieldValues);
        var calculation = priceCalculator.TryCalculate(context);

        if (!calculation.IsCalculated)
            return null;

        var snapshot = ProductPriceSnapshot.CreateFromCalculation(
            product,
            template,
            calculation,
            membershipId);

        await snapshotRepository.AddAsync(snapshot, ct);

        return snapshot;
    }

    public async Task<ProductPriceSnapshotResponse> GetActiveAsync(
        CompanyContext company,
        Guid productId,
        CancellationToken ct = default)
    {
        var snapshot = await snapshotRepository.GetActiveByProductIdAsync(productId, ct)
                       ?? throw new NotFoundException<ProductPriceSnapshot>(productId);

        EnsureCompanyAccess(company, snapshot.CompanyId);

        return snapshot.ToResponse();
    }

    public async Task<List<ProductPriceSnapshotResponse>> GetHistoryAsync(
        CompanyContext company,
        Guid productId,
        CancellationToken ct = default)
    {
        var product = await productRepository.GetByIdAsync(productId, ct)
                      ?? throw new NotFoundException<Product>(productId);

        EnsureCompanyAccess(company, product.CompanyId);

        var snapshots = await snapshotRepository.GetHistoryByProductIdAsync(productId, ct);

        return snapshots
            .Select(x => x.ToResponse())
            .ToList();
    }

    public async Task<ProductPriceSnapshotResponse> RecalculateAsync(
        RequestContext requestContext,
        Guid productId,
        CancellationToken ct = default)
    {
        var membershipId = requestContext.MembershipId;

        var product = await productRepository.GetDomainByIdAsync(productId, ct)
                      ?? throw new NotFoundException<Product>(productId);

        EnsureCompanyAccess(requestContext.Company, product.CompanyId);

        var template = await productTemplateRepository.GetFull(product.ProductTemplateId, ct)
                       ?? throw new NotFoundException<ProductTemplate>(product.ProductTemplateId);

        var fields = await fieldValueRepository.GetByOwners(
            FieldValueOwnerType.Product,
            [product.Id],
            product.CompanyId,
            ct);

        var context = pricingContextFactory.Create(template, product, fields);
        var calculation = priceCalculator.TryCalculate(context);

        if (!calculation.IsCalculated)
            throw new ValidationException(
                string.IsNullOrWhiteSpace(calculation.Message)
                    ? "Не удалось рассчитать цену."
                    : calculation.Message);

        var activeSnapshot = await snapshotRepository.GetActiveByProductIdAsync(productId, ct);
        activeSnapshot?.Supersede(membershipId);

        if (activeSnapshot is not null)
            snapshotRepository.Update(activeSnapshot);

        var snapshot = ProductPriceSnapshot.CreateFromCalculation(
            product,
            template,
            calculation,
            membershipId);

        await snapshotRepository.AddAsync(snapshot, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return snapshot.ToResponse();
    }

    public async Task<ProductPriceSnapshotResponse> CreateManualAsync(
        RequestContext requestContext,
        Guid productId,
        CreateManualPriceSnapshotRequest request,
        CancellationToken ct = default)
    {
        ArgumentNullException.ThrowIfNull(request);

        if (request.UnitPrice < 0)
            throw new ValidationException("Цена не может быть отрицательной.");

        var membershipId = requestContext.MembershipId;

        var product = await productRepository.GetDomainByIdAsync(productId, ct)
                      ?? throw new NotFoundException<Product>(productId);

        EnsureCompanyAccess(requestContext.Company, product.CompanyId);

        var template = await productTemplateRepository.GetFull(product.ProductTemplateId, ct)
                       ?? throw new NotFoundException<ProductTemplate>(product.ProductTemplateId);

        var activeSnapshot = await snapshotRepository.GetActiveByProductIdAsync(productId, ct);
        activeSnapshot?.Supersede(membershipId);

        if (activeSnapshot is not null)
            snapshotRepository.Update(activeSnapshot);

        var snapshot = ProductPriceSnapshot.CreateManual(
            product,
            template,
            request.UnitPrice,
            membershipId,
            request.Currency,
            request.Reason,
            request.SourceName,
            request.SourceUrl);

        await snapshotRepository.AddAsync(snapshot, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return snapshot.ToResponse();
    }

    private static void EnsureCompanyAccess(CompanyContext company, Guid companyId)
    {
        if (company.CompanyId != companyId)
            throw new ForbiddenAccessException();
    }
}
