using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.Auth.Domain.Repositories;

public interface IAuthUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken ct = default);
}
