using Core.CPQ.ProductConfigurator.Contract.Dto.Products;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;
using ContractPackagingBreakdownItem = Core.CPQ.ProductConfigurator.Contract.Dto.Products.PackagingBreakdownItem;

namespace Core.CPQ.ProductConfigurator.Application.Services.Products;

internal static class PricingCalculationResultMapper
{
    public static PriceCalcResult ToResponse(this PricingCalculationResult result)
    {
        return new PriceCalcResult
        {
            IsCalculated = result.IsCalculated,
            UnitPrice = result.UnitPrice,
            TotalPrice = result.TotalPrice,
            Message = result.Message,
            Packaging = result.Packaging?
                .Select(x => new ContractPackagingBreakdownItem
                {
                    UnitsPerPack = x.UnitsPerPack,
                    PackPrice = x.PackPrice,
                    PacksCount = x.PacksCount
                })
                .ToList()
        };
    }
}
