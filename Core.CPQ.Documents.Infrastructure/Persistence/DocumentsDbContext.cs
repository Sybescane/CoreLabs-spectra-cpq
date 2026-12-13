using Core.CPQ.Documents.Infrastructure.Persistence.Configurations;
using Core.CPQ.Documents.Infrastructure.Persistence.Entities;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.Documents.Infrastructure.Persistence;

public sealed class DocumentsDbContext(DbContextOptions<DocumentsDbContext> options)
    : DbContext(options)
{
    public DbSet<DocumentTemplateEntity> DocumentTemplates => Set<DocumentTemplateEntity>();

    public DbSet<DocumentTemplateVersionEntity> DocumentTemplateVersions => Set<DocumentTemplateVersionEntity>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfiguration(new DocumentTemplateConfiguration());
        builder.ApplyConfiguration(new DocumentTemplateVersionConfiguration());
    }
}
