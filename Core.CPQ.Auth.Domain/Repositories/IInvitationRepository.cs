using Core.CPQ.Auth.Domain.Entities;
using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.Auth.Domain.Repositories;

public interface IInvitationRepository : IRepository<Invitation>
{
    Task<List<Invitation>> GetByCompanyAsync(Guid companyId, CancellationToken ct = default);
    Task<Invitation?> GetByIdAsync(Guid id, Guid companyId, CancellationToken ct = default);
    Task<Invitation?> GetValidByTokenAsync(string token, CancellationToken ct = default);
    Task<Invitation?> GetByEmailAsync(Guid companyId, string email, CancellationToken ct = default);
    Task<Invitation?> GetPendingByEmailAsync(Guid companyId, string email, CancellationToken ct = default);
}
