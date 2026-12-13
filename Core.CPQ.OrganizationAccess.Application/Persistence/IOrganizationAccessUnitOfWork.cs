using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.OrganizationAccess.Application.Persistence;

public interface IOrganizationAccessUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken ct = default);
}
