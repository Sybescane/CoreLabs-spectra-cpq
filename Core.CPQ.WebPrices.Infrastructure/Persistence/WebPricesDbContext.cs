using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Infrastructure.Persistence.Outbox;
using Core.CPQ.WebPrices.Infrastructure.Persistence.Configurations;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.WebPrices.Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext модуля WebPrices.
/// </summary>
public sealed class WebPricesDbContext(DbContextOptions<WebPricesDbContext> options)
    : DbContext(options)
{
    /// <summary>
    /// Таблица WebPrices-задач.
    /// </summary>
    public DbSet<WebPriceJob> WebPriceJobs => Set<WebPriceJob>();

    /// <summary>
    /// Таблица строк WebPrices-задач.
    /// </summary>
    public DbSet<WebPriceJobItem> WebPriceJobItems => Set<WebPriceJobItem>();

    /// <summary>
    /// Таблица уникальных результатов поисковых запросов WebPrices-задач.
    /// </summary>
    public DbSet<WebPriceQueryResult> WebPriceQueryResults => Set<WebPriceQueryResult>();

    /// <summary>
    /// Таблица найденных кандидатов цен.
    /// </summary>
    public DbSet<WebPriceJobCandidate> WebPriceJobCandidates => Set<WebPriceJobCandidate>();

    /// <summary>
    /// Таблица deferred search requests.
    /// </summary>
    public DbSet<WebPriceSearchRequest> WebPriceSearchRequests => Set<WebPriceSearchRequest>();

    /// <summary>
    /// Таблица сохраненных ссылок поисковой выдачи.
    /// </summary>
    public DbSet<WebPriceSearchLinks> WebPriceSearchLinks => Set<WebPriceSearchLinks>();

    /// <summary>
    /// Таблица outbox-сообщений WebPrices.
    /// </summary>
    public DbSet<WebPriceOutboxMessage> WebPriceOutboxMessages => Set<WebPriceOutboxMessage>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.ApplyConfiguration(new WebPriceJobConfiguration());
        builder.ApplyConfiguration(new WebPriceQueryResultConfiguration());
        builder.ApplyConfiguration(new WebPriceJobItemConfiguration());
        builder.ApplyConfiguration(new WebPriceJobCandidateConfiguration());
        builder.ApplyConfiguration(new WebPriceSearchRequestConfiguration());
        builder.ApplyConfiguration(new WebPriceSearchLinksConfiguration());
        builder.ApplyConfiguration(new WebPriceOutboxMessageConfiguration());
    }
}
