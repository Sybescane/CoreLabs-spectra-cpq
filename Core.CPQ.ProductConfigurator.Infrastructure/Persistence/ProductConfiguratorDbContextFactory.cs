using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Persistence;

internal sealed class ProductConfiguratorDbContextFactory : IDesignTimeDbContextFactory<ProductConfiguratorDbContext>
{
    public ProductConfiguratorDbContext CreateDbContext(string[] args)
    {
        var options = new DbContextOptionsBuilder<ProductConfiguratorDbContext>()
            .UseNpgsql(
                "Host=localhost;Port=5432;Database=corecpq_product_configurator;Username=cpq;Password=cpqpassword",
                b => b.MigrationsAssembly(typeof(ProductConfiguratorDbContext).Assembly.FullName))
            .Options;

        return new ProductConfiguratorDbContext(options);
    }
}
