using Core.CPQ.Documents.Application.Persistence;

namespace Core.CPQ.Documents.Infrastructure.Persistence;

internal sealed class DocumentsUnitOfWork(DocumentsDbContext dbContext) : IDocumentsUnitOfWork
{
    public Task<int> SaveChangesAsync(CancellationToken ct = default)
        => dbContext.SaveChangesAsync(ct);
}
