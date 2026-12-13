using CompanyEntity = Core.CPQ.Company.Domain.Entities.Company;
using Core.CPQ.Company.Domain.Repositories;
using Core.CPQ.Framework.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.Company.Infrastructure.Persistence.Repositories;

internal class CompanyRepository(CompanyDbContext context) : EfRepository<CompanyEntity>(context), ICompanyRepository
{
    public Task<CompanyEntity?> GetByInnAsync(string inn, CancellationToken cancellationToken = default)
    {
        return Set.FirstOrDefaultAsync(x => x.Inn == inn, cancellationToken);
    }
}
