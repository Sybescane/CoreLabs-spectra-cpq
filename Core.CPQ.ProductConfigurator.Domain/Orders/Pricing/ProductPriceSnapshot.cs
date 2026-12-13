using Core.CPQ.Framework.Common;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

namespace Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;

public class ProductPriceSnapshot : DomainEntity
{
    private readonly List<ProductPriceSnapshotPackagingItem> _packaging = [];

    private ProductPriceSnapshot()
    {
    }

    private ProductPriceSnapshot(
        Guid id,
        Guid companyId,
        Guid orderId,
        Guid variantId,
        Guid productId,
        Guid productTemplateId,
        int productTemplateVersion,
        int quantity,
        string currency,
        PricingMode pricingMode,
        ProductPriceSourceType calculatedSourceType,
        ProductPriceSourceType selectedSourceType,
        double? calculatedUnitPrice,
        double? calculatedTotalPrice,
        double finalUnitPrice,
        double finalTotalPrice,
        string? sourceName,
        string? sourceUrl,
        string? calculationMessage,
        bool isManualOverride,
        string? overrideReason,
        ProductPriceSnapshotStatus status,
        DateTime pricedAt,
        AuditInfo auditInfo,
        IEnumerable<ProductPriceSnapshotPackagingItem>? packaging = null)
        : base(id)
    {
        EnsureGuidIsNotEmpty(companyId, nameof(companyId));
        EnsureGuidIsNotEmpty(orderId, nameof(orderId));
        EnsureGuidIsNotEmpty(variantId, nameof(variantId));
        EnsureGuidIsNotEmpty(productId, nameof(productId));
        EnsureGuidIsNotEmpty(productTemplateId, nameof(productTemplateId));

        if (productTemplateVersion <= 0)
            throw new ArgumentException("Product template version must be greater than zero", nameof(productTemplateVersion));

        if (quantity <= 0)
            throw new ArgumentException("Quantity must be greater than zero", nameof(quantity));

        EnsurePriceIsValid(calculatedUnitPrice, nameof(calculatedUnitPrice));
        EnsurePriceIsValid(calculatedTotalPrice, nameof(calculatedTotalPrice));
        EnsurePriceIsValid(finalUnitPrice, nameof(finalUnitPrice));
        EnsurePriceIsValid(finalTotalPrice, nameof(finalTotalPrice));

        CompanyId = companyId;
        OrderId = orderId;
        VariantId = variantId;
        ProductId = productId;
        ProductTemplateId = productTemplateId;
        ProductTemplateVersion = productTemplateVersion;
        Quantity = quantity;
        Currency = NormalizeCurrency(currency);
        PricingMode = pricingMode;
        CalculatedSourceType = calculatedSourceType;
        SelectedSourceType = selectedSourceType;
        CalculatedUnitPrice = calculatedUnitPrice;
        CalculatedTotalPrice = calculatedTotalPrice;
        FinalUnitPrice = finalUnitPrice;
        FinalTotalPrice = finalTotalPrice;
        SourceName = NormalizeOptionalText(sourceName);
        SourceUrl = NormalizeOptionalText(sourceUrl);
        CalculationMessage = NormalizeOptionalText(calculationMessage);
        IsManualOverride = isManualOverride;
        OverrideReason = NormalizeOptionalText(overrideReason);
        Status = status;
        PricedAt = pricedAt;
        AuditInfo = auditInfo ?? throw new ArgumentNullException(nameof(auditInfo));

        if (packaging is not null)
            _packaging.AddRange(packaging);
    }

    public Guid CompanyId { get; private set; }

    public Guid OrderId { get; private set; }

    public Guid VariantId { get; private set; }

    public Guid ProductId { get; private set; }

    public Guid ProductTemplateId { get; private set; }

    public int ProductTemplateVersion { get; private set; }

    public int Quantity { get; private set; }

    public string Currency { get; private set; } = null!;

    public PricingMode PricingMode { get; private set; }

    public ProductPriceSourceType CalculatedSourceType { get; private set; }

    public ProductPriceSourceType SelectedSourceType { get; private set; }

    public double? CalculatedUnitPrice { get; private set; }

    public double? CalculatedTotalPrice { get; private set; }

    public double FinalUnitPrice { get; private set; }

    public double FinalTotalPrice { get; private set; }

    public string? SourceName { get; private set; }

    public string? SourceUrl { get; private set; }

    public string? CalculationMessage { get; private set; }

    public bool IsManualOverride { get; private set; }

    public string? OverrideReason { get; private set; }

    public ProductPriceSnapshotStatus Status { get; private set; }

    public DateTime PricedAt { get; private set; }

    public DateTime? SupersededAt { get; private set; }

    public Guid? SupersededBy { get; private set; }

    public AuditInfo AuditInfo { get; private set; } = null!;

    public IReadOnlyCollection<ProductPriceSnapshotPackagingItem> Packaging => _packaging;

    public static ProductPriceSnapshot CreateFromCalculation(
        Product product,
        ProductTemplate template,
        PricingCalculationResult calculation,
        Guid membershipId,
        string currency = "RUB",
        string? sourceName = null,
        string? sourceUrl = null)
    {
        if (product is null)
            throw new ArgumentNullException(nameof(product));

        if (template is null)
            throw new ArgumentNullException(nameof(template));

        if (calculation is null)
            throw new ArgumentNullException(nameof(calculation));

        EnsureProductMatchesTemplate(product, template);

        if (!calculation.IsCalculated || calculation.UnitPrice is null || calculation.TotalPrice is null)
            throw new InvalidOperationException("Cannot create price snapshot from failed calculation");

        var sourceType = ResolveSourceType(template.Pricing.PricingMode);
        var packaging = calculation.Packaging?
            .Select(x => ProductPriceSnapshotPackagingItem.Create(
                x.UnitsPerPack,
                x.PackPrice,
                x.PacksCount))
            .ToArray();

        return new ProductPriceSnapshot(
            id: Guid.NewGuid(),
            companyId: product.CompanyId,
            orderId: product.OrderId,
            variantId: product.VariantId,
            productId: product.Id,
            productTemplateId: template.Id,
            productTemplateVersion: template.Version,
            quantity: product.Quantity,
            currency: currency,
            pricingMode: template.Pricing.PricingMode,
            calculatedSourceType: sourceType,
            selectedSourceType: sourceType,
            calculatedUnitPrice: calculation.UnitPrice.Value,
            calculatedTotalPrice: calculation.TotalPrice.Value,
            finalUnitPrice: calculation.UnitPrice.Value,
            finalTotalPrice: calculation.TotalPrice.Value,
            sourceName: sourceName,
            sourceUrl: sourceUrl,
            calculationMessage: calculation.Message,
            isManualOverride: false,
            overrideReason: null,
            status: ProductPriceSnapshotStatus.Active,
            pricedAt: DateTime.UtcNow,
            auditInfo: AuditInfo.Create(membershipId),
            packaging: packaging);
    }

    public static ProductPriceSnapshot CreateManual(
        Product product,
        ProductTemplate template,
        double unitPrice,
        Guid membershipId,
        string currency = "RUB",
        string? reason = null,
        string? sourceName = null,
        string? sourceUrl = null)
    {
        if (product is null)
            throw new ArgumentNullException(nameof(product));

        if (template is null)
            throw new ArgumentNullException(nameof(template));

        EnsureProductMatchesTemplate(product, template);
        EnsurePriceIsValid(unitPrice, nameof(unitPrice));

        return new ProductPriceSnapshot(
            id: Guid.NewGuid(),
            companyId: product.CompanyId,
            orderId: product.OrderId,
            variantId: product.VariantId,
            productId: product.Id,
            productTemplateId: template.Id,
            productTemplateVersion: template.Version,
            quantity: product.Quantity,
            currency: currency,
            pricingMode: template.Pricing.PricingMode,
            calculatedSourceType: ProductPriceSourceType.ManualOverride,
            selectedSourceType: ProductPriceSourceType.ManualOverride,
            calculatedUnitPrice: null,
            calculatedTotalPrice: null,
            finalUnitPrice: unitPrice,
            finalTotalPrice: unitPrice * product.Quantity,
            sourceName: sourceName,
            sourceUrl: sourceUrl,
            calculationMessage: null,
            isManualOverride: true,
            overrideReason: reason,
            status: ProductPriceSnapshotStatus.Active,
            pricedAt: DateTime.UtcNow,
            auditInfo: AuditInfo.Create(membershipId));
    }

    public static ProductPriceSnapshot Restore(
        Guid id,
        Guid companyId,
        Guid orderId,
        Guid variantId,
        Guid productId,
        Guid productTemplateId,
        int productTemplateVersion,
        int quantity,
        string currency,
        PricingMode pricingMode,
        ProductPriceSourceType calculatedSourceType,
        ProductPriceSourceType selectedSourceType,
        double? calculatedUnitPrice,
        double? calculatedTotalPrice,
        double finalUnitPrice,
        double finalTotalPrice,
        string? sourceName,
        string? sourceUrl,
        string? calculationMessage,
        bool isManualOverride,
        string? overrideReason,
        ProductPriceSnapshotStatus status,
        DateTime pricedAt,
        DateTime? supersededAt,
        Guid? supersededBy,
        AuditInfo auditInfo,
        IEnumerable<ProductPriceSnapshotPackagingItem>? packaging = null)
    {
        var snapshot = new ProductPriceSnapshot(
            id,
            companyId,
            orderId,
            variantId,
            productId,
            productTemplateId,
            productTemplateVersion,
            quantity,
            currency,
            pricingMode,
            calculatedSourceType,
            selectedSourceType,
            calculatedUnitPrice,
            calculatedTotalPrice,
            finalUnitPrice,
            finalTotalPrice,
            sourceName,
            sourceUrl,
            calculationMessage,
            isManualOverride,
            overrideReason,
            status,
            pricedAt,
            auditInfo,
            packaging);

        snapshot.SupersededAt = supersededAt;
        snapshot.SupersededBy = supersededBy;

        return snapshot;
    }

    public void OverrideFinalPrice(
        double unitPrice,
        Guid membershipId,
        string? reason = null)
    {
        EnsureCanBeChanged();
        EnsurePriceIsValid(unitPrice, nameof(unitPrice));

        FinalUnitPrice = unitPrice;
        FinalTotalPrice = unitPrice * Quantity;
        SelectedSourceType = ProductPriceSourceType.ManualOverride;
        IsManualOverride = true;
        OverrideReason = NormalizeOptionalText(reason);
        AuditInfo.Touch(membershipId);
    }

    public void MarkStale(Guid membershipId)
    {
        EnsureCanBeChanged();

        Status = ProductPriceSnapshotStatus.Stale;
        AuditInfo.Touch(membershipId);
    }

    public void Supersede(Guid membershipId)
    {
        if (Status == ProductPriceSnapshotStatus.Superseded)
            return;

        Status = ProductPriceSnapshotStatus.Superseded;
        SupersededAt = DateTime.UtcNow;
        SupersededBy = membershipId;
        AuditInfo.Touch(membershipId);
    }

    private void EnsureCanBeChanged()
    {
        if (Status == ProductPriceSnapshotStatus.Superseded)
            throw new InvalidOperationException("Superseded price snapshot cannot be changed");
    }

    private static ProductPriceSourceType ResolveSourceType(PricingMode pricingMode)
    {
        return pricingMode switch
        {
            PricingMode.Simple => ProductPriceSourceType.CatalogFixedPrice,
            PricingMode.Formula => ProductPriceSourceType.FormulaCalculated,
            PricingMode.PackagingOptimized => ProductPriceSourceType.PackagingOptimized,
            _ => ProductPriceSourceType.Unknown
        };
    }

    private static void EnsureProductMatchesTemplate(
        Product product,
        ProductTemplate template)
    {
        if (product.CompanyId != template.CompanyId)
            throw new InvalidOperationException("Product template belongs to another company");

        if (product.ProductTemplateId != template.Id)
            throw new InvalidOperationException("Product was created from another template");
    }

    private static void EnsureGuidIsNotEmpty(Guid value, string argumentName)
    {
        if (value == Guid.Empty)
            throw new ArgumentException("Id must not be empty", argumentName);
    }

    private static void EnsurePriceIsValid(double value, string argumentName)
    {
        if (double.IsNaN(value) || double.IsInfinity(value) || value < 0)
            throw new ArgumentException("Price must be a non-negative finite number", argumentName);
    }

    private static void EnsurePriceIsValid(double? value, string argumentName)
    {
        if (value is null)
            return;

        EnsurePriceIsValid(value.Value, argumentName);
    }

    private static string NormalizeCurrency(string currency)
    {
        if (string.IsNullOrWhiteSpace(currency))
            throw new ArgumentException("Currency is required", nameof(currency));

        var normalized = currency.Trim().ToUpperInvariant();

        if (normalized.Length != 3)
            throw new ArgumentException("Currency must be a three-letter ISO code", nameof(currency));

        return normalized;
    }

    private static string? NormalizeOptionalText(string? value)
    {
        return string.IsNullOrWhiteSpace(value)
            ? null
            : value.Trim();
    }
}
