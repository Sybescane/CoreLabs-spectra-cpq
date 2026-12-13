namespace Core.CPQ.ProductConfigurator.Contract.Dto.Products;

public record PriceCalcResult
{
    public bool IsCalculated { get; init; }
    public double? UnitPrice { get; init; }
    public double? TotalPrice { get; init; }
    public string? Message { get; init; }
    public Guid? SnapshotId { get; init; }
    public bool IsSnapshot { get; init; }
    public string? SnapshotStatus { get; init; }
    public string? SourceType { get; init; }
    public bool IsManualOverride { get; init; }
    public double? CalculatedUnitPrice { get; init; }
    public double? CalculatedTotalPrice { get; init; }
    public string? OverrideReason { get; init; }

    public List<PackagingBreakdownItem>? Packaging { get; init; }
}

public record PackagingBreakdownItem
{
    public int UnitsPerPack { get; init; }
    public double PackPrice { get; init; }
    public int PacksCount { get; init; }

    public int TotalUnits => UnitsPerPack * PacksCount;
    public double TotalPrice => PacksCount * PackPrice;
}
