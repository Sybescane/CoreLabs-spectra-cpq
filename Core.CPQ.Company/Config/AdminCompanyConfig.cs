using Core.CPQ.Company.Contract.Enum;

namespace Core.CPQ.Company.Config;

public record AdminCompanyConfig
{
    public required string Name { get; init; }
    public required string Inn {get; init; }
    public required string Address { get; init; }
    public required int MaxWorkerCount { get; init; }
    public required CompanyStatus Status { get; init; }
    public required CompanyTariffPlan TariffPlan { get; init; }
    public required List<string> SystemFeatures { get; init; }
}