using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;

namespace Core.CPQ.WebPrices.Domain.UnitTests.Jobs;

public sealed class WebPriceSearchRequestTests
{
    private static readonly Guid JobId = Guid.Parse("11111111-1111-1111-1111-111111111111");
    private static readonly Guid JobItemId = Guid.Parse("22222222-2222-2222-2222-222222222222");
    private static readonly DateTime Now = new(2026, 6, 27, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void Create_CreatesRequestWaitingForSubmission()
    {
        var request = WebPriceSearchRequest.Create(JobId, JobItemId, "lamp", 10, Now);

        Assert.NotEqual(Guid.Empty, request.Id);
        Assert.Equal(JobId, request.JobId);
        Assert.Equal(JobItemId, request.JobItemId);
        Assert.Equal(WebPriceSearchRequestStatus.Created, request.Status);
        Assert.True(request.RequiresSubmission);
        Assert.False(request.HasCompletedResult);
        Assert.Equal("lamp", request.Query);
        Assert.Equal(10, request.MaxLinks);
        Assert.Equal(Now, request.CreatedAt);
        Assert.Equal("[]", request.LinksJson);
    }

    [Fact]
    public void MarkSubmitted_MovesRequestToWaitingAndSetsPollTime()
    {
        var request = CreateRequest();

        request.MarkSubmitted(" operation-1 ", Now, Now.AddSeconds(5));

        Assert.Equal(WebPriceSearchRequestStatus.Waiting, request.Status);
        Assert.Equal("operation-1", request.OperationId);
        Assert.Equal(Now, request.SubmittedAt);
        Assert.Equal(Now.AddSeconds(5), request.NextPollAt);
        Assert.False(request.RequiresSubmission);
        Assert.False(request.CanBePolled(Now.AddSeconds(4)));
        Assert.True(request.CanBePolled(Now.AddSeconds(5)));
    }

    [Fact]
    public void MarkStillRunning_IncrementsPollAttemptsAndSchedulesNextPoll()
    {
        var request = CreateWaitingRequest();

        request.MarkStillRunning(Now.AddSeconds(5), Now.AddSeconds(20));

        Assert.Equal(WebPriceSearchRequestStatus.Waiting, request.Status);
        Assert.Equal(Now.AddSeconds(5), request.LastPolledAt);
        Assert.Equal(Now.AddSeconds(20), request.NextPollAt);
        Assert.Equal(1, request.PollAttempts);
    }

    [Fact]
    public void MarkCompleted_SavesLinksAndFinishesRequest()
    {
        var request = CreateWaitingRequest();

        request.MarkCompleted("[{\"url\":\"https://supplier.example\"}]", Now.AddSeconds(5));

        Assert.Equal(WebPriceSearchRequestStatus.Completed, request.Status);
        Assert.True(request.HasCompletedResult);
        Assert.Equal("[{\"url\":\"https://supplier.example\"}]", request.LinksJson);
        Assert.Equal(Now.AddSeconds(5), request.LastPolledAt);
        Assert.Equal(Now.AddSeconds(5), request.FinishedAt);
        Assert.Null(request.NextPollAt);
        Assert.Equal(1, request.PollAttempts);
    }

    [Fact]
    public void MarkFailed_FinishesActiveRequestWithError()
    {
        var request = CreateWaitingRequest();

        request.MarkFailed("external error", Now.AddSeconds(5));

        Assert.Equal(WebPriceSearchRequestStatus.Failed, request.Status);
        Assert.Equal("external error", request.Error);
        Assert.Equal(Now.AddSeconds(5), request.LastPolledAt);
        Assert.Equal(Now.AddSeconds(5), request.FinishedAt);
        Assert.Null(request.NextPollAt);
    }

    [Fact]
    public void Cancel_FinishesActiveRequestWithoutError()
    {
        var request = CreateWaitingRequest();

        request.Cancel(Now.AddSeconds(5));

        Assert.Equal(WebPriceSearchRequestStatus.Cancelled, request.Status);
        Assert.Equal(Now.AddSeconds(5), request.FinishedAt);
        Assert.Null(request.NextPollAt);
    }

    [Fact]
    public void MarkCompleted_CanOnlyBeCalledForWaitingRequest()
    {
        var request = CreateRequest();

        Assert.Throws<DomainException>(() => request.MarkCompleted("[]", Now));
    }

    private static WebPriceSearchRequest CreateRequest()
    {
        return WebPriceSearchRequest.Create(JobId, JobItemId, "lamp", 10, Now);
    }

    private static WebPriceSearchRequest CreateWaitingRequest()
    {
        var request = CreateRequest();
        request.MarkSubmitted("operation-1", Now, Now.AddSeconds(5));
        return request;
    }
}
