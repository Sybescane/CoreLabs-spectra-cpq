using Core.CPQ.Company.Config;
using Core.CPQ.Company.Contract;
using CompanyEntity = Core.CPQ.Company.Domain.Entities.Company;
using Core.CPQ.Company.Domain.Repositories;
using Core.CPQ.Framework.Features;
using Core.CPQ.Framework.Persistence;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.Company;

internal class AdminCompanyInitializer(
    ICompanyRepository companyRepository,
    ICompanyUnitOfWork unitOfWork,
    AdminCompanyConfig adminCompanyConfig,
    ISystemFeatureCatalog featureCatalog,
    ILogger<AdminCompanyInitializer> logger)
    : IAdminCompanyInitializer
{
    public async Task<Guid> Initialize()
    {
        var existing = await companyRepository.GetByInnAsync(adminCompanyConfig.Inn);
        if (existing != null)
        {
            logger.LogInformation("Company {Inn} already exists.", adminCompanyConfig.Inn);
            return existing.Id;
        }

        var company = new CompanyEntity
        {
            Id = Guid.NewGuid(),
            Name = adminCompanyConfig.Name,
            Inn = adminCompanyConfig.Inn,
            Address = adminCompanyConfig.Address,
            MaxWorkerCount = adminCompanyConfig.MaxWorkerCount,
            Status = adminCompanyConfig.Status,
            TariffPlan = adminCompanyConfig.TariffPlan,
            SystemFeatures = featureCatalog.GetAll().Select(x => x.Id).ToList(),
            AuditInfo = new Audit
            {
                CreatedAt = DateTime.UtcNow,
                CreatedBy = "system",
                UpdatedAt = DateTime.UtcNow,
                UpdatedBy = "system"
            }
        };
        await companyRepository.AddAsync(company);
        await unitOfWork.SaveChangesAsync();
        logger.LogInformation("Created default organization with ID: {Id}", company.Id);
        return company.Id;
    }
}
