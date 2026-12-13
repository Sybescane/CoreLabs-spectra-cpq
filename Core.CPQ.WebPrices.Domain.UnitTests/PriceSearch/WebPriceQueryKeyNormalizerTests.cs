using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Domain.UnitTests.PriceSearch;

public sealed class WebPriceQueryKeyNormalizerTests
{
    private readonly IWebPriceQueryKeyNormalizer _normalizer = new WebPriceQueryKeyNormalizer();

    [Fact]
    public void Normalize_ReturnsSameQueryKeyForEquivalentQueries()
    {
        var left = "  Кабель\tЁлка\u00A010 мм  ";
        var right = "кабель е\u0308лка 10   мм";

        Assert.Equal(_normalizer.Normalize(left), _normalizer.Normalize(right));
    }

    [Fact]
    public void Normalize_DoesNotApplyAggressiveReplacements()
    {
        var left = _normalizer.Normalize("Кабель ВВГнг-LS 3x2.5");
        var right = _normalizer.Normalize("Кабель ВВГнг LS 3x2.5");

        Assert.NotEqual(left, right);
    }
}
