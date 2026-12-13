using Core.CPQ.Documents.Application.Persistence;
using Core.CPQ.Documents.Application.Persistence.Repositories;
using Core.CPQ.Documents.Application.Services;
using Core.CPQ.Documents.Infrastructure.Persistence;
using Core.CPQ.Documents.Infrastructure.Persistence.Repositories;
using Core.CPQ.Documents.Infrastructure.Templates;
using Core.CPQ.Framework.EfCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.Documents.Infrastructure;

public static class DocumentsInfrastructureServiceCollectionExtensions
{
    public static IServiceCollection AddDocumentsInfrastructure(
        this IServiceCollection services,
        string connectionString)
    {
        services.AddDbContext<DocumentsDbContext>(options =>
        {
            options.UseNpgsql(
                connectionString,
                b => b.MigrationsAssembly(typeof(DocumentsDbContext).Assembly.FullName));
        });

        services.AddDbMigrator<DocumentsDbContext>();
        services.AddScoped<IDocumentsUnitOfWork, DocumentsUnitOfWork>();
        services.AddScoped<IDocumentTemplateRepository, DocumentTemplateRepository>();
        services.AddScoped<IDocumentTemplateHtmlAnalyzer, ScribanDocumentTemplateHtmlAnalyzer>();

        return services;
    }
}
