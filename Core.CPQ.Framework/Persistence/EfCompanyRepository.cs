using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.Framework.Persistence;

public class EfCompanyRepository<TEntity>(DbContext context) : EfRepository<TEntity>(context)
    where TEntity : CompanyEntity
{
    public virtual async Task<List<TEntity>> GetByCompanyAsync(
        Guid companyId,
        CancellationToken ct = default)
    {
        return await Set
            .Where(x => x.CompanyId == companyId)
            .ToListAsync(ct);
    }

    public virtual async Task<TEntity?> GetByIdAsync(
        Guid id,
        Guid companyId,
        CancellationToken ct = default)
    {
        return await Set
            .FirstOrDefaultAsync(
                x => x.Id == id && x.CompanyId == companyId,
                ct);
    }
}
