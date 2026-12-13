namespace Core.CPQ.ProductConfigurator.Contract.Dto.ProductPriceSnapshots;

public sealed record CreateManualPriceSnapshotRequest
{
    public double UnitPrice { get; init; }

    public string Currency { get; init; } = "RUB";

    public string? Reason { get; init; }

    public string? SourceName { get; init; }

    public string? SourceUrl { get; init; }
}
