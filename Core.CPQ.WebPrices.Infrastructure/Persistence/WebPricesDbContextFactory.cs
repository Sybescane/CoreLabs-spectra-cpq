using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Core.CPQ.WebPrices.Infrastructure.Persistence;

/// <summary>
/// EF Core DbContext модуля WebPrices.
/// </summary>
internal sealed class WebPricesDbContextFactory : IDesignTimeDbContextFactory<WebPricesDbContext>
{
    /// <summary>
    /// Создает design-time DbContext для EF Core migrations.
    /// </summary>
    public WebPricesDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<WebPricesDbContext>()
            .UseNpgsql(
                "Host=localhost;Port=5432;Database=corecpq_web_prices;Username=cpq;Password=cpqpassword",
                b => b.MigrationsAssembly(typeof(WebPricesDbContext).Assembly.FullName))
            .Options;

        return new WebPricesDbContext(options);
    }
}
