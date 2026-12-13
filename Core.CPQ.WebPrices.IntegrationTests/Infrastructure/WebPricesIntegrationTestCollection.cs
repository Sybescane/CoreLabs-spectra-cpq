namespace Core.CPQ.WebPrices.IntegrationTests.Infrastructure;

[CollectionDefinition("WebPrices integration tests", DisableParallelization = true)]
public sealed class WebPricesIntegrationTestCollection
    : ICollectionFixture<WebPricesIntegrationTestFixture>
{
    public const string Name = "WebPrices integration tests";
}
