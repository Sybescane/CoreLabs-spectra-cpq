using CompanyEntity = Core.CPQ.Company.Domain.Entities.Company;
using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.Company.Domain.Repositories;

public interface ICompanyRepository : IRepository<CompanyEntity>
{
    Task<CompanyEntity?> GetByInnAsync(string inn, CancellationToken cancellationToken = default);
}
