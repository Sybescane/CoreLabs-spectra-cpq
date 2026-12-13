using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Context;
using Core.CPQ.Framework.Features;
using Core.CPQ.WebPrices.Application.Services;
using Core.CPQ.WebPrices.Contract;

namespace Core.CPQ.WebPrices.Application.UnitTests.Services;

public sealed class WebPricesFeatureGuardTests
{
    [Fact]
    public async Task EnsureAvailableAsync_ThrowsWhenCompanyDoesNotHaveWebPricesFeature()
    {
        var featureChecker = new FakeFeatureChecker(hasFeature: false);
        var guard = new WebPricesFeatureGuard(featureChecker);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() =>
            guard.EnsureAvailableAsync(CreateContext(isSuperAdmin: false)));
        Assert.Equal(WebPricesFeatureIds.WebPriceSearch, featureChecker.CheckedFeatureId);
    }

    [Fact]
    public async Task EnsureAvailableAsync_ChecksFeatureForSuperAdminActor()
    {
        var featureChecker = new FakeFeatureChecker(hasFeature: false);
        var guard = new WebPricesFeatureGuard(featureChecker);

        await Assert.ThrowsAsync<ForbiddenAccessException>(() =>
            guard.EnsureAvailableAsync(CreateContext(isSuperAdmin: true)));
        Assert.Equal(WebPricesFeatureIds.WebPriceSearch, featureChecker.CheckedFeatureId);
    }

    private static RequestContext CreateContext(bool isSuperAdmin) =>
        new(
            new CompanyContext(Guid.Parse("11111111-1111-1111-1111-111111111111")),
            new ActorContext(Guid.NewGuid(), "Test User", isSuperAdmin, new HashSet<string>()));

    private sealed class FakeFeatureChecker(bool hasFeature) : IFeatureChecker
    {
        public string? CheckedFeatureId { get; private set; }

        public Task<bool> HasFeatureAsync(
            Guid companyId,
            string featureId,
            CancellationToken ct = default)
        {
            throw new NotSupportedException();
        }

        public Task EnsureFeatureAsync(
            Guid companyId,
            string featureId,
            CancellationToken ct = default)
        {
            CheckedFeatureId = featureId;

            if (!hasFeature)
                throw new ForbiddenAccessException();

            return Task.CompletedTask;
        }
    }
}
