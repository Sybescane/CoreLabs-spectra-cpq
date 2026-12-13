using Core.CPQ.Support.Domain;
using Core.CPQ.Support.Domain.Repositories;
using Core.CPQ.Support.Infrastructure.Entities;
using Core.CPQ.Support.Infrastructure.Mappers;
using Core.CPQ.Support.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.Support.Infrastructure.Repositories;

internal class SupportRequestRepository(SupportDbContext dbContext)
    : ISupportRequestRepository
{
    public async Task AddAsync(SupportRequest domain, CancellationToken ct)
    {
        var entity = SupportRequestMapper.ToEntity(domain);

        await dbContext.Set<SupportRequestEntity>()
            .AddAsync(entity, ct);
    }

    public async Task<SupportRequest?> GetByIdAsync(Guid id, CancellationToken ct)
    {
        var entity = await dbContext.Set<SupportRequestEntity>()
            .Include(x => x.Attachments)
            .FirstOrDefaultAsync(x => x.Id == id, ct);

        return entity is null ? null : SupportRequestMapper.ToDomain(entity);
    }
}
