using Core.CPQ.Framework.Bus.RabbitMq.Messages;
using Core.CPQ.Framework.Common;
using Core.CPQ.Framework.Common.Time;
using Core.CPQ.Framework.Persistence;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Application.PriceSearch;
using Core.CPQ.WebPrices.Application.PriceSearch.Providers;
using Core.CPQ.WebPrices.Application.PriceSearch.Strategies;
using Core.CPQ.WebPrices.Contract.Messages;
using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Core.CPQ.WebPrices.Application.UnitTests.PriceSearch;

public sealed class DeferredWebPriceJobProcessingStrategyTests
{
    private static readonly DateTime Now = new(2026, 6, 27, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task ProcessAsync_SubmitsPendingQueryResultAndMovesLinkedItemsToWaiting()
    {
        var job = CreateRunningJob();
        var queryResult = job.QueryResults.Single();
        var provider = new FakeDeferredSearchProvider
        {
            Submission = new DeferredSearchSubmission("operation-1")
        };
        var strategy = CreateStrategy(job, provider, clock: new MutableClock(Now));

        await strategy.ProcessAsync(job, queryResult);

        Assert.Equal(WebPriceItemStatus.WaitingSearchResult, queryResult.Status);
        Assert.Equal("operation-1", queryResult.OperationId);
        Assert.Equal(Now, queryResult.SubmittedAt);
        Assert.Equal(Now.AddSeconds(5), queryResult.NextPollAt);
        Assert.All(job.Items, item => Assert.Equal(WebPriceItemStatus.WaitingSearchResult, item.Status));
        Assert.Equal(1, provider.SubmitCalls);
        Assert.Equal(0, provider.PollCalls);
    }

    [Fact]
    public async Task ProcessAsync_RetryableSubmitFailureSchedulesQueryResultRetry()
    {
        var job = CreateRunningJob();
        var queryResult = job.QueryResults.Single();
        var outbox = new FakeOutbox();
        var provider = new FakeDeferredSearchProvider
        {
            SubmitException = new HttpRequestException(
                "Response status code does not indicate success: 429 (Too Many Requests).")
        };
        var strategy = CreateStrategy(job, provider, outbox: outbox);

        await strategy.ProcessAsync(job, queryResult);

        Assert.Equal(WebPriceItemStatus.Processing, queryResult.Status);
        Assert.Equal(1, queryResult.PollAttempts);
        Assert.Equal(Now.AddSeconds(30), queryResult.NextPollAt);
        Assert.All(job.Items, item => Assert.Equal(WebPriceItemStatus.Processing, item.Status));
        var outboxMessage = Assert.Single(outbox.Messages);
        Assert.Equal(WebPricesRabbitMqTopology.QueryResultProcessingRequestedRoutingKey, outboxMessage.RoutingKey);
        Assert.Equal(Now.AddSeconds(30), outboxMessage.AvailableAt);
        var message = Assert.IsType<WebPriceQueryResultProcessingRequested>(outboxMessage.Message);
        Assert.Equal(queryResult.Id, message.QueryResultId);
    }

    [Fact]
    public async Task ProcessAsync_NonRetryableSubmitFailureFailsQueryResultAndLinkedItems()
    {
        var job = CreateRunningJob();
        var queryResult = job.QueryResults.Single();
        var provider = new FakeDeferredSearchProvider
        {
            SubmitException = new InvalidOperationException("provider failed")
        };
        var strategy = CreateStrategy(job, provider);

        await strategy.ProcessAsync(job, queryResult);

        Assert.Equal(WebPriceItemStatus.SearchFailed, queryResult.Status);
        Assert.Equal("provider failed", queryResult.Error);
        Assert.Equal(Now, queryResult.CompletedAt);
        Assert.All(job.Items, item =>
        {
            Assert.Equal(WebPriceItemStatus.SearchFailed, item.Status);
            Assert.Equal("provider failed", item.Error);
        });
    }

    private static DeferredWebPriceJobProcessingStrategy CreateStrategy(
        WebPriceJob job,
        FakeDeferredSearchProvider provider,
        FakeOutbox? outbox = null,
        MutableClock? clock = null)
    {
        return new DeferredWebPriceJobProcessingStrategy(
            clock ?? new MutableClock(Now),
            new FakeJobRepository(job),
            new FakeUnitOfWork(),
            outbox ?? new FakeOutbox(),
            provider,
            new NoopSubmitThrottle(),
            Options.Create(new WebPriceSearchProcessingOptions
            {
                DeferredInitialPollDelay = TimeSpan.FromSeconds(5),
                DeferredSubmitRetryInitialDelay = TimeSpan.FromSeconds(30),
                DeferredSubmitRetryMaxDelay = TimeSpan.FromMinutes(5)
            }),
            NullLogger<DeferredWebPriceJobProcessingStrategy>.Instance);
    }

    private static WebPriceJob CreateRunningJob()
    {
        var job = WebPriceJob.Create(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            AuditInfo.Create(Guid.Parse("22222222-2222-2222-2222-222222222222")),
            "products.xlsx",
            "web-prices/source.xlsx",
            10,
            "Товар",
            searchMode: WebPriceSearchMode.Deferred);
        job.AddItem(2, "A1", "lamp a1");
        job.AddItem(3, "A2", "lamp a1");
        job.Start(Now);
        return job;
    }

    private sealed class MutableClock(DateTime utcNow) : IClock
    {
        public DateTime UtcNow { get; set; } = utcNow;
    }

    private sealed class FakeJobRepository(WebPriceJob job) : IWebPriceJobRepository
    {
        public Task<WebPriceJob?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            return Task.FromResult(job.Id == id ? job : null);
        }

        public Task<WebPriceJob?> GetByIdWithItemsAsync(Guid id, CancellationToken ct = default)
        {
            return GetByIdAsync(id, ct);
        }

        public Task<WebPriceJob?> GetByQueryResultIdWithItemsAsync(Guid queryResultId, CancellationToken ct = default)
        {
            return Task.FromResult(job.QueryResults.Any(x => x.Id == queryResultId) ? job : null);
        }

        public Task<IReadOnlyCollection<WebPriceJob>> ListByCompanyAsync(Guid companyId, CancellationToken ct = default)
        {
            return Task.FromResult<IReadOnlyCollection<WebPriceJob>>([]);
        }

        public Task<WebPriceJobStatus?> GetStatusAsync(Guid id, CancellationToken ct = default)
        {
            return Task.FromResult<WebPriceJobStatus?>(job.Id == id ? job.Status : null);
        }

        public Task<IReadOnlyCollection<Guid>> ListFinalizableJobIdsAsync(CancellationToken ct = default)
        {
            return Task.FromResult<IReadOnlyCollection<Guid>>([]);
        }

        public Task<WebPriceJob?> GetFinalizableByIdForUpdateAsync(Guid id, CancellationToken ct = default)
        {
            return Task.FromResult<WebPriceJob?>(null);
        }

        public Task<IReadOnlyCollection<WebPriceItemResult>> ListItemResultsAsync(
            Guid jobId,
            CancellationToken ct = default)
        {
            return Task.FromResult<IReadOnlyCollection<WebPriceItemResult>>([]);
        }

        public Task AddAsync(WebPriceJob job, CancellationToken ct = default)
        {
            throw new NotSupportedException();
        }

        public void Update(WebPriceJob job)
        {
        }

        public Task<bool> ExistsAsync(Guid id, CancellationToken ct = default)
        {
            return Task.FromResult(job.Id == id);
        }
    }

    private sealed class FakeDeferredSearchProvider : IDeferredWebSearchProvider
    {
        private readonly Queue<DeferredSearchResult> _results = [];

        public DeferredSearchSubmission Submission { get; init; } = new("operation-1");

        public Exception? SubmitException { get; init; }

        public IReadOnlyCollection<DeferredSearchResult> Results
        {
            init
            {
                foreach (var result in value)
                    _results.Enqueue(result);
            }
        }

        public int SubmitCalls { get; private set; }

        public int PollCalls { get; private set; }

        public Task<DeferredSearchSubmission> SubmitDeferredAsync(
            string query,
            int limit,
            CancellationToken ct = default)
        {
            SubmitCalls++;
            if (SubmitException is not null)
                throw SubmitException;

            return Task.FromResult(Submission);
        }

        public Task<DeferredSearchResult> GetDeferredResultAsync(
            string operationId,
            int limit,
            CancellationToken ct = default)
        {
            PollCalls++;
            return Task.FromResult(_results.Dequeue());
        }
    }

    private sealed class FakeOutbox : IWebPricesOutbox
    {
        public List<OutboxCall> Messages { get; } = [];

        public Task AddAsync<TMessage>(
            string exchange,
            string routingKey,
            TMessage message,
            DateTime? availableAt = null,
            bool persistent = true,
            CancellationToken ct = default)
            where TMessage : RabbitMqMessage
        {
            Messages.Add(new OutboxCall(exchange, routingKey, message, availableAt));
            return Task.CompletedTask;
        }
    }

    private sealed record OutboxCall(
        string Exchange,
        string RoutingKey,
        RabbitMqMessage Message,
        DateTime? AvailableAt);

    private sealed class NoopSubmitThrottle : IDeferredWebSearchSubmitThrottle
    {
        public Task WaitAsync(CancellationToken ct = default)
        {
            return Task.CompletedTask;
        }
    }

    private sealed class FakeUnitOfWork : IWebPricesUnitOfWork
    {
        public Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            return Task.FromResult(1);
        }

        public Task<IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken ct = default)
        {
            throw new NotSupportedException();
        }
    }
}
