using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Domain.UnitTests.Jobs;

public sealed class WebPriceQueryResultTests
{
    private static readonly Guid JobId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid QueryResultId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly DateTime Now = new(2026, 6, 27, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Create_ValidatesRequiredValues()
    {
        Assert.Throws<DomainException>(() =>
            WebPriceQueryResult.Create(Guid.Empty, "lamp", "lamp", 10, WebPriceSearchMode.Sync, Now));

        Assert.Throws<DomainException>(() =>
            WebPriceQueryResult.Create(JobId, "", "lamp", 10, WebPriceSearchMode.Sync, Now));

        Assert.Throws<DomainException>(() =>
            WebPriceQueryResult.Create(JobId, "lamp", "", 10, WebPriceSearchMode.Sync, Now));

        Assert.Throws<DomainException>(() =>
            WebPriceQueryResult.Create(JobId, "lamp", "lamp", 0, WebPriceSearchMode.Sync, Now));
    }

    [Fact]
    public void IsExpired_ReturnsFalseWhenExpiresAtIsNull()
    {
        var result = CreateResult();

        Assert.False(result.IsExpired(Now));
    }

    [Fact]
    public void IsExpired_ReturnsFalseBeforeExpiresAt()
    {
        var result = CreateResult();
        var expiresAt = Now.AddHours(1);
        result.MarkNoPriceFound(Now, expiresAt);

        Assert.False(result.IsExpired(expiresAt.AddTicks(-1)));
    }

    [Fact]
    public void IsExpired_ReturnsTrueAtAndAfterExpiresAt()
    {
        var result = CreateResult();
        var expiresAt = Now.AddHours(1);
        result.MarkNoPriceFound(Now, expiresAt);

        Assert.True(result.IsExpired(expiresAt));
        Assert.True(result.IsExpired(expiresAt.AddTicks(1)));
    }

    [Fact]
    public void MarkFound_RequiresCandidates()
    {
        var result = CreateResult();

        Assert.Throws<ArgumentNullException>(() => result.MarkFound(null!, Now));
        Assert.Throws<DomainException>(() => result.MarkFound([], Now));
    }

    [Fact]
    public void MarkFound_RequiresCandidatesForSameQueryResult()
    {
        var result = CreateResult();
        var candidate = CreateCandidate(Guid.Parse("33333333-3333-3333-3333-333333333333"));

        Assert.Throws<DomainException>(() => result.MarkFound([candidate], Now));
    }

    [Fact]
    public void MarkFound_SavesCandidatesAndExpiration()
    {
        var result = CreateResult();
        var expiresAt = Now.AddDays(1);
        var candidate = CreateCandidate(result.Id);

        result.MarkFound([candidate], Now, expiresAt);

        Assert.Equal(WebPriceItemStatus.Found, result.Status);
        Assert.Equal(Now, result.CompletedAt);
        Assert.Equal(expiresAt, result.ExpiresAt);
        Assert.Same(candidate, result.Candidates.Single());
    }

    [Fact]
    public void CandidateCreate_RequiresQueryResultId()
    {
        Assert.Throws<DomainException>(() => CreateCandidate(Guid.Empty));
    }

    [Fact]
    public void ItemCreate_RequiresQueryResultId()
    {
        Assert.Throws<DomainException>(() =>
            WebPriceJobItem.Create(JobId, Guid.Empty, 10, "P-1"));
    }

    [Fact]
    public void ItemCreate_SavesQueryResultIdentity()
    {
        var item = WebPriceJobItem.Create(JobId, QueryResultId, 10, "P-1");

        Assert.Equal(QueryResultId, item.QueryResultId);
        Assert.Equal(WebPriceItemStatus.Pending, item.Status);
    }

    private static WebPriceQueryResult CreateResult()
    {
        return WebPriceQueryResult.Create(
            JobId,
            "lamp",
            "lamp",
            10,
            WebPriceSearchMode.Sync,
            Now,
            QueryResultId);
    }

    private static WebPriceJobCandidate CreateCandidate(Guid queryResultId)
    {
        return WebPriceJobCandidate.Create(
            queryResultId,
            125m,
            "Supplier",
            "supplier.example",
            "https://supplier.example/lamp",
            "Lamp",
            "Lamp",
            PriceExtractionMethod.JsonLd);
    }
}
