using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Core.CPQ.Documents.Infrastructure.Persistence;

internal sealed class DocumentsDbContextFactory : IDesignTimeDbContextFactory<DocumentsDbContext>
{
    public DocumentsDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<DocumentsDbContext>()
            .UseNpgsql(
                "Host=localhost;Port=5432;Database=corecpq_documents;Username=cpq;Password=cpqpassword",
                b => b.MigrationsAssembly(typeof(DocumentsDbContext).Assembly.FullName))
            .Options;

        return new DocumentsDbContext(options);
    }
}
