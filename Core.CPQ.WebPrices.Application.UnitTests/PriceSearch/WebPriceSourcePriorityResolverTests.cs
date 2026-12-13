using Core.CPQ.WebPrices.Application.PriceSearch;
using Microsoft.Extensions.Options;

namespace Core.CPQ.WebPrices.Application.UnitTests.PriceSearch;

public sealed class WebPriceSourcePriorityResolverTests
{
    [Theory]
    [InlineData("etm.ru", "")]
    [InlineData("www.etm.ru", "")]
    [InlineData("shop.etm.ru", "")]
    [InlineData("", "https://www.etm.ru/catalog/product")]
    public void Resolve_ReturnsPriorityForEtmDomainAndSubdomains(string domain, string url)
    {
        var resolver = new DefaultWebPriceSourcePriorityResolver(
            Options.Create(new WebPriceSourcePriorityOptions()));

        var priority = resolver.Resolve(domain, url);

        Assert.Equal(100, priority.Priority);
        Assert.Equal("Приоритетный источник: etm.ru", priority.Reason);
    }

    [Fact]
    public void Resolve_ReturnsNoPriorityForOtherDomains()
    {
        var resolver = new DefaultWebPriceSourcePriorityResolver(
            Options.Create(new WebPriceSourcePriorityOptions()));

        var priority = resolver.Resolve("example.com", "https://example.com/product");

        Assert.Equal(0, priority.Priority);
        Assert.Empty(priority.Reason);
    }
}
