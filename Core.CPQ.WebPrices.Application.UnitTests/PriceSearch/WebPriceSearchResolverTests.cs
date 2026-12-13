using Core.CPQ.WebPrices.Application.PriceSearch;
using Core.CPQ.WebPrices.Application.PriceSearch.Strategies;
using Core.CPQ.WebPrices.Domain.PriceSearch;
using Microsoft.Extensions.Options;

namespace Core.CPQ.WebPrices.Application.UnitTests.PriceSearch;

public sealed class WebPriceSearchResolverTests
{
    [Theory]
    [InlineData(WebPriceSearchMode.Sync)]
    [InlineData(WebPriceSearchMode.Deferred)]
    public void SearchModeResolver_ReturnsConfiguredMode(WebPriceSearchMode mode)
    {
        var resolver = new WebPriceSearchModeResolver(Options.Create(new WebPriceSearchProcessingOptions
        {
            SearchMode = mode
        }));

        Assert.Equal(mode, resolver.Resolve());
    }

    [Fact]
    public void StrategyResolver_ReturnsStrategyByMode()
    {
        var sync = new StubStrategy(WebPriceSearchMode.Sync);
        var deferred = new StubStrategy(WebPriceSearchMode.Deferred);
        var resolver = new WebPriceQueryResultProcessingStrategyResolver([sync, deferred]);

        Assert.Same(deferred, resolver.Resolve(WebPriceSearchMode.Deferred));
        Assert.Same(sync, resolver.Resolve(WebPriceSearchMode.Sync));
    }

    [Fact]
    public void StrategyResolver_ThrowsWhenStrategyIsNotRegistered()
    {
        var resolver = new WebPriceQueryResultProcessingStrategyResolver([new StubStrategy(WebPriceSearchMode.Sync)]);

        Assert.Throws<InvalidOperationException>(() => resolver.Resolve(WebPriceSearchMode.Deferred));
    }

    private sealed class StubStrategy(WebPriceSearchMode mode) : IWebPriceQueryResultProcessingStrategy
    {
        public WebPriceSearchMode Mode { get; } = mode;

        public Task ProcessAsync(
            Domain.Jobs.WebPriceJob job,
            Domain.Jobs.WebPriceQueryResult queryResult,
            CancellationToken ct = default)
        {
            return Task.CompletedTask;
        }
    }
}
