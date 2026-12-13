using Core.CPQ.Company.Contract.Dto;
using CompanyEntity = Core.CPQ.Company.Domain.Entities.Company;

namespace Core.CPQ.Company.Mappers;

public static class CompanyMapper
{
    public static CompanyResponse ToResponse(CompanyEntity company)
    {
        return new CompanyResponse
        {
            Id = company.Id,
            Name = company.Name,
            Inn = company.Inn,
            Address = company.Address,
            MaxWorkerCount = company.MaxWorkerCount,
            Status = company.Status,
            TariffPlan = company.TariffPlan,
            SystemFeatures = company.SystemFeatures,
        };
    }
}
