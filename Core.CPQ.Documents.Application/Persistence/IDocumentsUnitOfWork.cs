namespace Core.CPQ.Documents.Application.Persistence;

public interface IDocumentsUnitOfWork
{
    Task<int> SaveChangesAsync(CancellationToken ct = default);
}
