using Core.CPQ.Framework.Persistence;
using Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;
using Core.CPQ.ProductConfigurator.Domain.Products;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class ProductPriceSnapshotEntity : CompanyEntity, IAuditable
{
    public required Guid OrderId { get; set; }

    public required Guid VariantId { get; set; }

    public required Guid ProductId { get; set; }

    public ProductEntity Product { get; set; } = null!;

    public required Guid ProductTemplateId { get; set; }

    public int ProductTemplateVersion { get; set; }

    public int Quantity { get; set; }

    public required string Currency { get; set; }

    public PricingMode PricingMode { get; set; }

    public ProductPriceSourceType CalculatedSourceType { get; set; }

    public ProductPriceSourceType SelectedSourceType { get; set; }

    public double? CalculatedUnitPrice { get; set; }

    public double? CalculatedTotalPrice { get; set; }

    public double FinalUnitPrice { get; set; }

    public double FinalTotalPrice { get; set; }

    public string? SourceName { get; set; }

    public string? SourceUrl { get; set; }

    public string? CalculationMessage { get; set; }

    public bool IsManualOverride { get; set; }

    public string? OverrideReason { get; set; }

    public ProductPriceSnapshotStatus Status { get; set; }

    public DateTime PricedAt { get; set; }

    public DateTime? SupersededAt { get; set; }

    public Guid? SupersededBy { get; set; }

    public string? PackagingJson { get; set; }

    public required Audit AuditInfo { get; set; }
}
