namespace Core.CPQ.ProductConfigurator.Contract.Dto.ProductPriceSnapshots;

public sealed record ProductPriceSnapshotResponse
{
    public Guid Id { get; init; }

    public Guid ProductId { get; init; }

    public Guid ProductTemplateId { get; init; }

    public int ProductTemplateVersion { get; init; }

    public int Quantity { get; init; }

    public string Currency { get; init; } = "RUB";

    public string PricingMode { get; init; } = string.Empty;

    public string CalculatedSourceType { get; init; } = string.Empty;

    public string SelectedSourceType { get; init; } = string.Empty;

    public double? CalculatedUnitPrice { get; init; }

    public double? CalculatedTotalPrice { get; init; }

    public double FinalUnitPrice { get; init; }

    public double FinalTotalPrice { get; init; }

    public string? SourceName { get; init; }

    public string? SourceUrl { get; init; }

    public string? CalculationMessage { get; init; }

    public bool IsManualOverride { get; init; }

    public string? OverrideReason { get; init; }

    public string Status { get; init; } = string.Empty;

    public DateTime PricedAt { get; init; }

    public DateTime? SupersededAt { get; init; }

    public Guid? SupersededBy { get; init; }

    public DateTime CreatedAt { get; init; }

    public Guid CreatedBy { get; init; }

    public DateTime UpdatedAt { get; init; }

    public Guid UpdatedBy { get; init; }

    public IReadOnlyCollection<ProductPriceSnapshotPackagingItemResponse> Packaging { get; init; } = [];
}

public sealed record ProductPriceSnapshotPackagingItemResponse
{
    public int UnitsPerPack { get; init; }

    public double PackPrice { get; init; }

    public int PacksCount { get; init; }

    public int TotalUnits => UnitsPerPack * PacksCount;

    public double TotalPrice => PackPrice * PacksCount;
}
