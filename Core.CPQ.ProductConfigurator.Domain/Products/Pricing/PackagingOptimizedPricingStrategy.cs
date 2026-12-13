namespace Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

public sealed class PackagingOptimizedPricingStrategy : IProductPricingStrategy
{
    public PricingMode Mode => PricingMode.PackagingOptimized;

    public PricingCalculationResult Calculate(PricingCalculationContext context)
    {
        var requiredUnits = context.Quantity;

        if (requiredUnits <= 0)
            return PricingCalculationResult.Success(0, 0);

        var options = context.Pricing.UnitOptions.ToList();

        if (options.Count == 0)
            return PricingCalculationResult.Fail("Нет вариантов упаковки.");

        var maxPackSize = options.Max(o => o.UnitsPerPack);
        var maxUnits = requiredUnits + maxPackSize;

        var dp = new double[maxUnits + 1];
        var choice = new int[maxUnits + 1];

        for (var i = 1; i <= maxUnits; i++)
            dp[i] = double.PositiveInfinity;

        dp[0] = 0;

        for (var i = 1; i <= maxUnits; i++)
        {
            foreach (var (opt, index) in options.Select((o, i) => (o, i)))
            {
                if (i - opt.UnitsPerPack < 0)
                    continue;

                var candidate = dp[i - opt.UnitsPerPack] + opt.PackPrice;

                if (candidate >= dp[i])
                    continue;

                dp[i] = candidate;
                choice[i] = index;
            }
        }

        double bestTotal = double.PositiveInfinity;
        var bestIndex = -1;

        for (var i = requiredUnits; i <= maxUnits; i++)
        {
            if (dp[i] >= bestTotal)
                continue;

            bestTotal = dp[i];
            bestIndex = i;
        }

        if (double.IsInfinity(bestTotal) || bestIndex == -1)
            return PricingCalculationResult.Fail("Не удалось рассчитать упаковку.");

        var breakdown = new Dictionary<int, int>();
        var cursor = bestIndex;

        while (cursor > 0)
        {
            var optIndex = choice[cursor];

            breakdown.TryAdd(optIndex, 0);
            breakdown[optIndex]++;

            cursor -= options[optIndex].UnitsPerPack;
        }

        var packaging = breakdown.Select(kvp =>
        {
            var opt = options[kvp.Key];

            return new PackagingBreakdownItem(
                opt.UnitsPerPack,
                opt.PackPrice,
                kvp.Value);
        }).ToList();

        var effectiveUnitPrice = bestTotal / requiredUnits;

        if (double.IsNaN(effectiveUnitPrice) || double.IsInfinity(effectiveUnitPrice))
            return PricingCalculationResult.Fail("Ошибка расчёта.");

        return PricingCalculationResult.Success(
            effectiveUnitPrice,
            bestTotal,
            packaging);
    }
}
