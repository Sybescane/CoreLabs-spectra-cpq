using Core.CPQ.Auth.Domain.Entities;
using Core.CPQ.Auth.Domain.Enums;
using Core.CPQ.Auth.Domain.Repositories;
using Core.CPQ.Framework.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.Auth.Infrastructure.Persistence.Repositories;

public class InvitationRepository(AuthDbContext context)
    : EfCompanyRepository<Invitation>(context), IInvitationRepository
{
    public override Task<List<Invitation>> GetByCompanyAsync(Guid companyId, CancellationToken ct = default)
    {
        return Set
            .Where(x => x.CompanyId == companyId)
            .ToListAsync(ct);
    }

    public async Task<Invitation?> GetValidByTokenAsync(string token, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        return await Set
            .FirstOrDefaultAsync(
                x => x.Token == token
                     && !x.Used
                     && x.ExpiresAt > now
                     && x.Status == InvitationStatus.Pending,
                ct);
    }

    public async Task<Invitation?> GetByEmailAsync(Guid companyId, string email, CancellationToken ct = default)
    {
        return await Set
            .FirstOrDefaultAsync(
                x => x.CompanyId == companyId && x.Email == email,
                ct);
    }

    public Task<Invitation?> GetPendingByEmailAsync(Guid companyId, string email, CancellationToken ct = default)
    {
        var now = DateTime.UtcNow;
        return Set.FirstOrDefaultAsync(
            x => x.CompanyId == companyId
                 && x.Email == email
                 && !x.Used
                 && x.ExpiresAt > now
                 && x.Status == InvitationStatus.Pending,
            ct);
    }
}
