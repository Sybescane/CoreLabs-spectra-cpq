using Core.CPQ.Company.Contract.Enum;

namespace Core.CPQ.Company.Contract.Dto;

public record CompanyUpdateRequest
{
    public required string Name { get; set; }

    public required string Inn { get; set; }

    public required string Address { get; set; }

    public required int MaxWorkerCount { get; set; }

    public CompanyStatus Status { get; set; }

    public CompanyTariffPlan TariffPlan { get; set; }
}
