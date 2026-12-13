using Core.CPQ.Company.Contract.Enum;

namespace Core.CPQ.Company.Contract.Dto;

public class CompanyResponse
{
    public required Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Inn { get; set; } = null!;

    public string Address { get; set; } = null!;

    public int MaxWorkerCount { get; set; }

    public CompanyStatus Status { get; set; }
    public CompanyTariffPlan TariffPlan { get; set; }
    public List<string> SystemFeatures { get; set; } = [];
}
