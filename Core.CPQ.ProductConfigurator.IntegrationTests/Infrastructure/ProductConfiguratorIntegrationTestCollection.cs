namespace Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;

[CollectionDefinition(Name, DisableParallelization = true)]
public sealed class ProductConfiguratorIntegrationTestCollection
    : ICollectionFixture<ProductConfiguratorIntegrationTestFixture>
{
    public const string Name = "ProductConfigurator integration tests";
}
