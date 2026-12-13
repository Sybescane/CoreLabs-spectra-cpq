using Core.CPQ.Framework.Features;
using Core.CPQ.WebPrices.Application;
using Core.CPQ.WebPrices.Contract;
using Microsoft.Extensions.DependencyInjection;

namespace Core.CPQ.WebPrices.Application.UnitTests.Services;

public sealed class WebPricesFeatureProviderRegistrationTests
{
    [Fact]
    public void AddWebPricesModule_RegistersWebPricesFeatureInSystemCatalog()
    {
        var services = new ServiceCollection().AddWebPricesModule();

        var catalog = services.BuildServiceProvider().GetRequiredService<ISystemFeatureCatalog>();

        var feature = catalog.GetById(WebPricesFeatureIds.WebPriceSearch);
        Assert.NotNull(feature);
        Assert.Equal("WebPrices", feature.Module);
    }
}
