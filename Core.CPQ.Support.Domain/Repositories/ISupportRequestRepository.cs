using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.Support.Domain.Repositories;

public interface ISupportRequestRepository
{
    Task AddAsync(SupportRequest request, CancellationToken ct);

    Task<SupportRequest?> GetByIdAsync(Guid id, CancellationToken ct);
}