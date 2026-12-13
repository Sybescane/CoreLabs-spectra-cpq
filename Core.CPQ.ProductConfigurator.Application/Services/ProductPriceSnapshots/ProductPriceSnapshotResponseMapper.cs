using Core.CPQ.ProductConfigurator.Contract.Dto.ProductPriceSnapshots;
using Core.CPQ.ProductConfigurator.Contract.Dto.Products;
using Core.CPQ.ProductConfigurator.Domain.Orders.Pricing;
using ContractPackagingBreakdownItem = Core.CPQ.ProductConfigurator.Contract.Dto.Products.PackagingBreakdownItem;

namespace Core.CPQ.ProductConfigurator.Application.Services.ProductPriceSnapshots;

internal static class ProductPriceSnapshotResponseMapper
{
    public static ProductPriceSnapshotResponse ToResponse(this ProductPriceSnapshot snapshot)
    {
        return new ProductPriceSnapshotResponse
        {
            Id = snapshot.Id,
            ProductId = snapshot.ProductId,
            ProductTemplateId = snapshot.ProductTemplateId,
            ProductTemplateVersion = snapshot.ProductTemplateVersion,
            Quantity = snapshot.Quantity,
            Currency = snapshot.Currency,
            PricingMode = snapshot.PricingMode.ToString(),
            CalculatedSourceType = snapshot.CalculatedSourceType.ToString(),
            SelectedSourceType = snapshot.SelectedSourceType.ToString(),
            CalculatedUnitPrice = snapshot.CalculatedUnitPrice,
            CalculatedTotalPrice = snapshot.CalculatedTotalPrice,
            FinalUnitPrice = snapshot.FinalUnitPrice,
            FinalTotalPrice = snapshot.FinalTotalPrice,
            SourceName = snapshot.SourceName,
            SourceUrl = snapshot.SourceUrl,
            CalculationMessage = snapshot.CalculationMessage,
            IsManualOverride = snapshot.IsManualOverride,
            OverrideReason = snapshot.OverrideReason,
            Status = snapshot.Status.ToString(),
            PricedAt = snapshot.PricedAt,
            SupersededAt = snapshot.SupersededAt,
            SupersededBy = snapshot.SupersededBy,
            CreatedAt = snapshot.AuditInfo.CreatedAt,
            CreatedBy = snapshot.AuditInfo.CreatedBy,
            UpdatedAt = snapshot.AuditInfo.UpdatedAt,
            UpdatedBy = snapshot.AuditInfo.UpdatedBy,
            Packaging = snapshot.Packaging
                .Select(x => new ProductPriceSnapshotPackagingItemResponse
                {
                    UnitsPerPack = x.UnitsPerPack,
                    PackPrice = x.PackPrice,
                    PacksCount = x.PacksCount
                })
                .ToList()
        };
    }

    public static PriceCalcResult ToPriceResponse(this ProductPriceSnapshot snapshot)
    {
        return new PriceCalcResult
        {
            IsCalculated = true,
            UnitPrice = snapshot.FinalUnitPrice,
            TotalPrice = snapshot.FinalTotalPrice,
            Message = BuildPriceMessage(snapshot),
            SnapshotId = snapshot.Id,
            IsSnapshot = true,
            SnapshotStatus = snapshot.Status.ToString(),
            SourceType = snapshot.SelectedSourceType.ToString(),
            IsManualOverride = snapshot.IsManualOverride,
            CalculatedUnitPrice = snapshot.CalculatedUnitPrice,
            CalculatedTotalPrice = snapshot.CalculatedTotalPrice,
            OverrideReason = snapshot.OverrideReason,
            Packaging = snapshot.Packaging
                .Select(x => new ContractPackagingBreakdownItem
                {
                    UnitsPerPack = x.UnitsPerPack,
                    PackPrice = x.PackPrice,
                    PacksCount = x.PacksCount
                })
                .ToList()
        };
    }

    private static string? BuildPriceMessage(ProductPriceSnapshot snapshot)
    {
        if (snapshot.Status == ProductPriceSnapshotStatus.Stale)
            return "Цена требует пересчёта.";

        return snapshot.CalculationMessage;
    }
}
