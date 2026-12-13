using Core.CPQ.Framework.Auth.Abstractions;
using Core.CPQ.Framework.Bus.RabbitMq.Messages;
using Core.CPQ.Framework.Common;
using Core.CPQ.Framework.Common.Time;
using Core.CPQ.Framework.Context;
using Core.CPQ.Framework.FileStorage.Interfaces;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;
using Core.CPQ.OrganizationAccess.Contract.Dto.Profile;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Core.CPQ.WebPrices.Application.Handlers;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Application.PriceSearch;
using Core.CPQ.WebPrices.Application.PriceSearch.Providers;
using Core.CPQ.WebPrices.Application.PriceSearch.Strategies;
using Core.CPQ.WebPrices.Application.Services;
using Core.CPQ.WebPrices.Contract.Commands;
using Core.CPQ.WebPrices.Contract.Messages;
using Core.CPQ.WebPrices.Contract.Queries;
using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace Core.CPQ.WebPrices.Application.UnitTests.Handlers;

public sealed class WebPriceJobHandlersTests
{
    [Fact]
    public async Task Submit_CreatesJobSavesSourceAndEnqueuesItemsExtraction()
    {
        var repository = new FakeJobRepository();
        var storage = new FakeStorage();
        var outbox = new FakeOutbox();
        var clock = new FakeClock(new DateTime(2026, 6, 20, 10, 0, 0, DateTimeKind.Utc));
        var handler = new SubmitWebPriceJobCommandHandler(
            clock,
            new FakeFeatureGuard(),
            storage,
            new FakeSearchModeResolver(WebPriceSearchMode.Deferred),
            repository,
            new FakeUnitOfWork(),
            outbox);

        var jobId = await handler.Handle(new SubmitWebPriceJobCommand
        {
            Context = CreateRequestContext(),
            File = new MemoryStream([1, 2, 3]),
            FileName = "products.xlsx",
            ContentType = "",
            ProductColumn = "Товар",
            MaxLinks = 7
        });

        Assert.NotEqual(Guid.Empty, jobId);
        Assert.NotNull(repository.Job);
        Assert.Equal(jobId, repository.Job.Id);
        Assert.Empty(repository.Job.Items);
        Assert.Equal("products.xlsx", repository.Job.OriginalFileName);
        Assert.Equal(7, repository.Job.MaxLinks);
        Assert.Equal(WebPriceSearchMode.Deferred, repository.Job.SearchMode);
        Assert.Equal(clock.UtcNow, repository.Job.AuditInfo.CreatedAt);
        Assert.Single(storage.Saves);
        Assert.EndsWith("/source/products.xlsx", storage.Saves[0].ObjectName);
        Assert.Single(outbox.Messages);
        Assert.Equal(WebPricesRabbitMqTopology.Exchange, outbox.Messages[0].Exchange);
        Assert.Equal(WebPricesRabbitMqTopology.JobItemsExtractionRequestedRoutingKey, outbox.Messages[0].RoutingKey);
        var message = Assert.IsType<WebPriceJobItemsExtractionRequested>(outbox.Messages[0].Message);
        Assert.Equal(jobId, message.JobId);
        Assert.Equal(clock.UtcNow, message.OccurredAt);
    }

    [Fact]
    public async Task ExtractItems_CreatesMissingItemsAndEnqueuesProcessingMessages()
    {
        var clock = new FakeClock(new DateTime(2026, 6, 20, 10, 0, 0, DateTimeKind.Utc));
        var job = WebPriceJob.Create(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            AuditInfo.Create(Guid.Parse("22222222-2222-2222-2222-222222222222"), clock.UtcNow),
            "products.xlsx",
            "web-prices/source.xlsx",
            7,
            "Товар",
            searchMode: WebPriceSearchMode.Deferred);
        job.AddItem(2, "A1", "lamp a1", clock.UtcNow);

        var repository = new FakeJobRepository(job);
        var outbox = new FakeOutbox();
        var handler = new ExtractWebPriceJobItemsCommandHandler(
            clock,
            repository,
            new FakeUnitOfWork(),
            new FakeStorage(),
            new FakeProductReader(
            [
                new WebPriceProduct(2, "A1", "lamp a1"),
                new WebPriceProduct(3, "A2", "lamp a2")
            ]),
            outbox,
            NullLogger<ExtractWebPriceJobItemsCommandHandler>.Instance);

        await handler.Handle(new ExtractWebPriceJobItemsCommand(job.Id));

        Assert.Equal(2, job.Items.Count);
        var createdItem = Assert.Single(job.Items.Where(x => x.RowNumber == 3));
        var createdQueryResult = job.QueryResults.Single(x => x.Id == createdItem.QueryResultId);
        Assert.Single(outbox.Messages);
        Assert.Equal(WebPricesRabbitMqTopology.QueryResultProcessingRequestedRoutingKey, outbox.Messages[0].RoutingKey);
        var message = Assert.IsType<WebPriceQueryResultProcessingRequested>(outbox.Messages[0].Message);
        Assert.Equal(job.Id, message.JobId);
        Assert.Equal(createdQueryResult.Id, message.QueryResultId);
        Assert.Equal(clock.UtcNow, message.OccurredAt);
    }

    [Fact]
    public async Task ExtractItems_DeduplicatesEquivalentQueriesAndEnqueuesOneProcessingMessage()
    {
        var clock = new FakeClock(new DateTime(2026, 6, 20, 10, 0, 0, DateTimeKind.Utc));
        var job = CreateDeferredJob(clock.UtcNow);
        var outbox = new FakeOutbox();
        var handler = new ExtractWebPriceJobItemsCommandHandler(
            clock,
            new FakeJobRepository(job),
            new FakeUnitOfWork(),
            new FakeStorage(),
            new FakeProductReader(
            [
                new WebPriceProduct(10, "A1", "  Кабель\tЁлка 10 мм "),
                new WebPriceProduct(13, "A2", "кабель е\u0308лка   10 мм")
            ]),
            outbox,
            NullLogger<ExtractWebPriceJobItemsCommandHandler>.Instance);

        await handler.Handle(new ExtractWebPriceJobItemsCommand(job.Id));

        Assert.Equal(2, job.Items.Count);
        var queryResult = Assert.Single(job.QueryResults);
        Assert.All(job.Items, item => Assert.Equal(queryResult.Id, item.QueryResultId));
        var outboxCall = Assert.Single(outbox.Messages);
        Assert.Equal(WebPricesRabbitMqTopology.QueryResultProcessingRequestedRoutingKey, outboxCall.RoutingKey);
        var message = Assert.IsType<WebPriceQueryResultProcessingRequested>(outboxCall.Message);
        Assert.Equal(queryResult.Id, message.QueryResultId);
    }

    [Fact]
    public async Task ExtractItems_DoesNotRepublishAlreadyProcessingQueryResultForNewDuplicateRow()
    {
        var clock = new FakeClock(new DateTime(2026, 6, 20, 10, 0, 0, DateTimeKind.Utc));
        var job = CreateDeferredJob(clock.UtcNow);
        var firstItem = job.AddItem(10, "A1", "lamp a1", clock.UtcNow);
        var queryResult = job.QueryResults.Single(x => x.Id == firstItem.QueryResultId);
        queryResult.StartProcessing(clock.UtcNow);
        job.SyncItemsFromQueryResult(queryResult.Id);
        var outbox = new FakeOutbox();
        var handler = new ExtractWebPriceJobItemsCommandHandler(
            clock,
            new FakeJobRepository(job),
            new FakeUnitOfWork(),
            new FakeStorage(),
            new FakeProductReader(
            [
                new WebPriceProduct(10, "A1", "lamp a1"),
                new WebPriceProduct(13, "A2", " LAMP   A1 ")
            ]),
            outbox,
            NullLogger<ExtractWebPriceJobItemsCommandHandler>.Instance);

        await handler.Handle(new ExtractWebPriceJobItemsCommand(job.Id));

        Assert.Equal(2, job.Items.Count);
        Assert.Single(job.QueryResults);
        var secondItem = job.Items.Single(x => x.RowNumber == 13);
        Assert.Equal(queryResult.Id, secondItem.QueryResultId);
        Assert.Equal(WebPriceItemStatus.Processing, secondItem.Status);
        Assert.Empty(outbox.Messages);
    }

    [Fact]
    public async Task ExtractItems_DoesNotRepublishExistingPendingQueryResultForNewDuplicateRow()
    {
        var clock = new FakeClock(new DateTime(2026, 6, 20, 10, 0, 0, DateTimeKind.Utc));
        var job = CreateDeferredJob(clock.UtcNow);
        var firstItem = job.AddItem(10, "A1", "lamp a1", clock.UtcNow);
        var queryResult = job.QueryResults.Single(x => x.Id == firstItem.QueryResultId);
        var outbox = new FakeOutbox();
        var handler = new ExtractWebPriceJobItemsCommandHandler(
            clock,
            new FakeJobRepository(job),
            new FakeUnitOfWork(),
            new FakeStorage(),
            new FakeProductReader(
            [
                new WebPriceProduct(10, "A1", "lamp a1"),
                new WebPriceProduct(13, "A2", " LAMP   A1 ")
            ]),
            outbox,
            NullLogger<ExtractWebPriceJobItemsCommandHandler>.Instance);

        await handler.Handle(new ExtractWebPriceJobItemsCommand(job.Id));

        Assert.Equal(2, job.Items.Count);
        Assert.Single(job.QueryResults);
        var secondItem = job.Items.Single(x => x.RowNumber == 13);
        Assert.Equal(queryResult.Id, secondItem.QueryResultId);
        Assert.Equal(WebPriceItemStatus.Pending, secondItem.Status);
        Assert.Empty(outbox.Messages);
    }

    [Fact]
    public async Task ProcessQueryResult_LoadsJobWithItemsAndProcessesQueryResult()
    {
        var clock = new FakeClock(new DateTime(2026, 6, 20, 10, 0, 0, DateTimeKind.Utc));
        var job = WebPriceJob.Create(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            AuditInfo.Create(Guid.Parse("22222222-2222-2222-2222-222222222222"), clock.UtcNow),
            "products.xlsx",
            "web-prices/source.xlsx",
            7,
            "Товар",
            searchMode: WebPriceSearchMode.Sync);
        var item = job.AddItem(2, "A1", "lamp a1", clock.UtcNow);
        var queryResult = job.QueryResults.Single(x => x.Id == item.QueryResultId);
        var jobRepository = new FakeJobRepository(job);
        var strategy = new FakeQueryResultProcessingStrategy(WebPriceSearchMode.Sync);
        var handler = new ProcessWebPriceQueryResultCommandHandler(
            clock,
            jobRepository,
            new FakeUnitOfWork(),
            new FakeQueryResultStrategyResolver(strategy),
            NullLogger<ProcessWebPriceQueryResultCommandHandler>.Instance);

        await handler.Handle(new ProcessWebPriceQueryResultCommand(job.Id, queryResult.Id));

        Assert.Equal(1, jobRepository.GetByIdWithItemsCalls);
        Assert.Same(job, strategy.Job);
        Assert.Same(queryResult, strategy.QueryResult);
    }

    [Fact]
    public async Task PollQueryResult_Completed_SavesLinksAndMovesQueryResultToExtraction()
    {
        var clock = new FakeClock(new DateTime(2026, 6, 20, 10, 0, 0, DateTimeKind.Utc));
        var job = CreateDeferredJob(clock.UtcNow);
        var item = job.AddItem(2, "A1", "lamp a1", clock.UtcNow);
        var queryResult = AttachWaitingQueryResult(job, item, clock.UtcNow);
        var searchProvider = new FakeDeferredSearchProvider
        {
            Results =
            [
                new DeferredSearchResult(
                    DeferredSearchResultStatus.Completed,
                    [new WebSearchLink("https://supplier.example/item", "supplier.example", "Lamp")])
            ]
        };
        var unitOfWork = new FakeUnitOfWork();
        var linksReadyPublisher = new FakeLinksReadyPublisher();
        var handler = new PollWebPriceQueryResultCommandHandler(
            clock,
            new FakeJobRepository(job),
            unitOfWork,
            searchProvider,
            linksReadyPublisher,
            Options.Create(new WebPriceSearchProcessingOptions()),
            NullLogger<PollWebPriceQueryResultCommandHandler>.Instance);

        await handler.Handle(new PollWebPriceQueryResultCommand(queryResult.Id));

        Assert.Equal(1, searchProvider.PollCalls);
        Assert.Equal(WebPriceItemStatus.Processing, queryResult.Status);
        Assert.Contains("supplier.example", queryResult.LinksJson);
        Assert.Equal(WebPriceItemStatus.Processing, item.Status);
        Assert.Single(linksReadyPublisher.Calls);
    }

    [Fact]
    public async Task PollQueryResult_Running_MovesNextPollAt()
    {
        var clock = new FakeClock(new DateTime(2026, 6, 20, 10, 0, 0, DateTimeKind.Utc));
        var job = CreateDeferredJob(clock.UtcNow);
        var item = job.AddItem(2, "A1", "lamp a1", clock.UtcNow);
        var queryResult = AttachWaitingQueryResult(job, item, clock.UtcNow);
        var searchProvider = new FakeDeferredSearchProvider
        {
            Results = [new DeferredSearchResult(DeferredSearchResultStatus.Running, [])]
        };
        var handler = new PollWebPriceQueryResultCommandHandler(
            clock,
            new FakeJobRepository(job),
            new FakeUnitOfWork(),
            searchProvider,
            new FakeLinksReadyPublisher(),
            Options.Create(new WebPriceSearchProcessingOptions
            {
                DeferredInitialPollDelay = TimeSpan.FromSeconds(7)
            }),
            NullLogger<PollWebPriceQueryResultCommandHandler>.Instance);

        await handler.Handle(new PollWebPriceQueryResultCommand(queryResult.Id));

        Assert.Equal(1, searchProvider.PollCalls);
        Assert.Equal(WebPriceItemStatus.WaitingSearchResult, queryResult.Status);
        Assert.Equal(clock.UtcNow.AddSeconds(7), queryResult.NextPollAt);
    }

    [Fact]
    public async Task Resume_RepublishesOnlyResetQueryResults()
    {
        var clock = new FakeClock(new DateTime(2026, 6, 20, 10, 0, 0, DateTimeKind.Utc));
        var job = CreateDeferredJob(clock.UtcNow);
        var foundItem = job.AddItem(2, "A1", "lamp a1", clock.UtcNow);
        var failedItem = job.AddItem(3, "A2", "lamp a2", clock.UtcNow);
        var foundQueryResult = job.QueryResults.Single(x => x.Id == foundItem.QueryResultId);
        var failedQueryResult = job.QueryResults.Single(x => x.Id == failedItem.QueryResultId);
        var candidate = WebPriceJobCandidate.Create(
            foundQueryResult.Id,
            100m,
            "Supplier",
            "supplier.example",
            "https://supplier.example/a",
            "Supplier A",
            "Lamp A",
            PriceExtractionMethod.JsonLd);
        foundQueryResult.StartProcessing(clock.UtcNow);
        foundQueryResult.MarkFound([candidate], clock.UtcNow.AddSeconds(1));
        job.SyncItemsFromQueryResult(foundQueryResult.Id);
        failedQueryResult.StartProcessing(clock.UtcNow);
        failedQueryResult.MarkSearchFailed("search failed", clock.UtcNow.AddSeconds(1));
        job.SyncItemsFromQueryResult(failedQueryResult.Id);
        job.Fail("job failed", clock.UtcNow.AddSeconds(2));

        var outbox = new FakeOutbox();
        var handler = new ResumeWebPriceJobCommandHandler(
            clock,
            new FakeJobRepository(job),
            new FakeUnitOfWork(),
            outbox);

        await handler.Handle(new ResumeWebPriceJobCommand(job.Id));

        Assert.Equal(WebPriceJobStatus.Queued, job.Status);
        Assert.Equal(WebPriceItemStatus.Found, foundQueryResult.Status);
        Assert.Equal(WebPriceItemStatus.Found, foundItem.Status);
        Assert.Equal(WebPriceItemStatus.Pending, failedQueryResult.Status);
        Assert.Equal(WebPriceItemStatus.Pending, failedItem.Status);
        var outboxCall = Assert.Single(outbox.Messages);
        Assert.Equal(WebPricesRabbitMqTopology.QueryResultProcessingRequestedRoutingKey, outboxCall.RoutingKey);
        var message = Assert.IsType<WebPriceQueryResultProcessingRequested>(outboxCall.Message);
        Assert.Equal(failedQueryResult.Id, message.QueryResultId);
    }

    [Fact]
    public async Task GetWebPriceJob_ReturnsCalculatedProgress()
    {
        var job = WebPriceJob.Create(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            AuditInfo.Create(Guid.Parse("22222222-2222-2222-2222-222222222222")),
            "products.xlsx",
            "web-prices/source.xlsx",
            10,
            "Товар");
        job.AddItem(2, "A1", "lamp a1");
        job.AddItem(3, "A2", "lamp a2");
        var foundItem = job.Items.First(x => x.RowNumber == 2);
        var foundQueryResult = job.QueryResults.Single(x => x.Id == foundItem.QueryResultId);
        foundQueryResult.StartProcessing(DateTime.UtcNow);
        foundQueryResult.MarkFound(
            [
                WebPriceJobCandidate.Create(
                    foundQueryResult.Id,
                    100m,
                    "Supplier",
                    "supplier.example",
                    "https://supplier.example/a",
                    "Supplier A",
                    "Lamp A",
                    PriceExtractionMethod.JsonLd)
            ],
            DateTime.UtcNow);
        job.SyncItemsFromQueryResult(foundQueryResult.Id);

        var noPriceItem = job.Items.First(x => x.RowNumber == 3);
        var noPriceQueryResult = job.QueryResults.Single(x => x.Id == noPriceItem.QueryResultId);
        noPriceQueryResult.MarkNoPriceFound(DateTime.UtcNow);
        job.SyncItemsFromQueryResult(noPriceQueryResult.Id);

        var handler = new GetWebPriceJobQueryHandler(
            new FakeJobRepository(job),
            new FakeMembershipDirectoryService(new MemberDto
            {
                Id = Guid.Parse("22222222-2222-2222-2222-222222222222"),
                Fio = "Test User",
                Email = "user@example.com"
            }));

        var response = await handler.Handle(new GetWebPriceJobQuery(job.Id));

        Assert.Equal(job.Id, response.Id);
        Assert.Equal("Queued", response.Status);
        Assert.Equal(Guid.Parse("22222222-2222-2222-2222-222222222222"), response.SubmittedBy.Id);
        Assert.Equal("Test User", response.SubmittedBy.Fio);
        Assert.Equal("user@example.com", response.SubmittedBy.Email);
        Assert.Equal(2, response.TotalItems);
        Assert.Equal(2, response.ProcessedItems);
        Assert.Equal(1, response.SuccessItems);
        Assert.Equal(1, response.FailedItems);
    }

    [Fact]
    public async Task GetWebPriceJobs_ReturnsCurrentCompanyShortJobs()
    {
        var companyId = Guid.Parse("11111111-1111-1111-1111-111111111111");
        var anotherCompanyId = Guid.Parse("33333333-3333-3333-3333-333333333333");
        var membershipId = Guid.Parse("22222222-2222-2222-2222-222222222222");
        var firstJob = WebPriceJob.Create(
            companyId,
            AuditInfo.Create(membershipId, new DateTime(2026, 6, 20, 10, 0, 0, DateTimeKind.Utc)),
            "first.xlsx",
            "web-prices/first.xlsx",
            10,
            "Товар");
        firstJob.AddItem(2, "A1", "lamp a1");

        var secondJob = WebPriceJob.Create(
            companyId,
            AuditInfo.Create(membershipId, new DateTime(2026, 6, 21, 10, 0, 0, DateTimeKind.Utc)),
            "second.xlsx",
            "web-prices/second.xlsx",
            10,
            "Товар");
        secondJob.AddItem(2, "B1", "lamp b1");
        secondJob.Items.First().MarkNoPriceFound(DateTime.UtcNow);

        var anotherCompanyJob = WebPriceJob.Create(
            anotherCompanyId,
            AuditInfo.Create(membershipId, new DateTime(2026, 6, 22, 10, 0, 0, DateTimeKind.Utc)),
            "another.xlsx",
            "web-prices/another.xlsx",
            10,
            "Товар");

        var handler = new GetWebPriceJobsQueryHandler(
            new FakeJobRepository(firstJob, secondJob, anotherCompanyJob));

        var response = await handler.Handle(new GetWebPriceJobsQuery(new CompanyContext(companyId)));

        Assert.Collection(
            response,
            job =>
            {
                Assert.Equal(secondJob.Id, job.Id);
                Assert.Equal("second.xlsx", job.OriginalFileName);
                Assert.Equal(1, job.TotalItems);
                Assert.Equal(1, job.FailedItems);
            },
            job =>
            {
                Assert.Equal(firstJob.Id, job.Id);
                Assert.Equal("first.xlsx", job.OriginalFileName);
                Assert.Equal(1, job.TotalItems);
                Assert.Equal(0, job.ProcessedItems);
            });
    }

    [Fact]
    public async Task GetWebPriceJobSource_ReturnsOriginalExcel()
    {
        var job = WebPriceJob.Create(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            AuditInfo.Create(Guid.Parse("22222222-2222-2222-2222-222222222222")),
            "products.xlsx",
            "web-prices/source/products.xlsx",
            10,
            "Товар");
        var storage = new FakeStorage();
        var handler = new GetWebPriceJobSourceQueryHandler(new FakeJobRepository(job), storage);

        var response = await handler.Handle(new GetWebPriceJobSourceQuery(job.Id));

        Assert.Equal("products.xlsx", response.FileName);
        Assert.Equal("application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", response.ContentType);
        Assert.Single(storage.Gets);
        Assert.Equal("webprices", storage.Gets[0].BucketName);
        Assert.Equal(job.SourceObjectName, storage.Gets[0].ObjectName);
    }

    [Fact]
    public async Task FinalizeWebPriceJob_FinalizesJobWithTerminalItems()
    {
        var clock = new FakeClock(new DateTime(2026, 6, 20, 10, 0, 0, DateTimeKind.Utc));
        var job = WebPriceJob.Create(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            AuditInfo.Create(Guid.Parse("22222222-2222-2222-2222-222222222222")),
            "products.xlsx",
            "web-prices/source.xlsx",
            2,
            "Товар");
        var item = job.AddItem(2, "A1", "lamp a1");
        var queryResult = job.QueryResults.Single(x => x.Id == item.QueryResultId);
        queryResult.StartProcessing(clock.UtcNow);
        queryResult.MarkFound(
            [
                WebPriceJobCandidate.Create(
                    queryResult.Id,
                    100m,
                    "Supplier",
                    "supplier.example",
                    "https://supplier.example/a",
                    "Supplier A",
                    "Lamp A",
                    PriceExtractionMethod.JsonLd)
            ],
            clock.UtcNow);
        job.SyncItemsFromQueryResult(queryResult.Id);

        var repository = new FakeJobRepository(job);
        var storage = new FakeStorage();
        var writer = new FakeResultWriter();
        var handler = new FinalizeWebPriceJobCommandHandler(
            clock,
            repository,
            new FakeUnitOfWork(),
            storage,
            writer,
            NullLogger<FinalizeWebPriceJobCommandHandler>.Instance);

        await handler.Handle(new FinalizeWebPriceJobCommand(job.Id));

        Assert.Equal(WebPriceJobStatus.Completed, job.Status);
        Assert.False(string.IsNullOrWhiteSpace(job.ResultObjectName));
        Assert.True(writer.WasCalled);
        Assert.Single(storage.Saves);
    }

    [Fact]
    public async Task FinalizeWebPriceJob_ProjectsDuplicateItemsThroughSharedQueryResultCandidates()
    {
        var clock = new FakeClock(new DateTime(2026, 6, 20, 10, 0, 0, DateTimeKind.Utc));
        var job = WebPriceJob.Create(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            AuditInfo.Create(Guid.Parse("22222222-2222-2222-2222-222222222222")),
            "products.xlsx",
            "web-prices/source.xlsx",
            2,
            "Товар");
        var firstItem = job.AddItem(10, "A1", "  Кабель\tЁлка 10 мм ");
        var secondItem = job.AddItem(13, "A2", "кабель е\u0308лка   10 мм");
        var queryResult = Assert.Single(job.QueryResults);
        Assert.Equal(queryResult.Id, firstItem.QueryResultId);
        Assert.Equal(queryResult.Id, secondItem.QueryResultId);

        queryResult.StartProcessing(clock.UtcNow);
        queryResult.MarkFound(
            [
                WebPriceJobCandidate.Create(
                    queryResult.Id,
                    100m,
                    "Supplier",
                    "supplier.example",
                    "https://supplier.example/a",
                    "Supplier A",
                    "Lamp A",
                    PriceExtractionMethod.JsonLd)
            ],
            clock.UtcNow);
        job.SyncItemsFromQueryResult(queryResult.Id);

        var writer = new FakeResultWriter();
        var handler = new FinalizeWebPriceJobCommandHandler(
            clock,
            new FakeJobRepository(job),
            new FakeUnitOfWork(),
            new FakeStorage(),
            writer,
            NullLogger<FinalizeWebPriceJobCommandHandler>.Instance);

        await handler.Handle(new FinalizeWebPriceJobCommand(job.Id));

        Assert.Equal(WebPriceJobStatus.Completed, job.Status);
        var results = writer.LastResults.OrderBy(x => x.RowNumber).ToArray();
        Assert.Equal([10, 13], results.Select(x => x.RowNumber).ToArray());
        Assert.All(results, result =>
        {
            Assert.Equal(WebPriceItemStatus.Found, result.Status);
            var candidate = Assert.Single(result.Candidates);
            Assert.Equal("https://supplier.example/a", candidate.SourceUrl);
            Assert.Equal(100m, candidate.UnitPrice);
        });
    }

    private sealed class FakeClock(DateTime utcNow) : IClock
    {
        public DateTime UtcNow { get; } = utcNow;
    }

    private static RequestContext CreateRequestContext(
        Guid? companyId = null,
        Guid? membershipId = null)
    {
        var resolvedMembershipId = membershipId ?? Guid.Parse("22222222-2222-2222-2222-222222222222");

        return new RequestContext(
            new CompanyContext(companyId ?? Guid.Parse("11111111-1111-1111-1111-111111111111")),
            new ActorContext(
                resolvedMembershipId,
                "Test User",
                false,
                new HashSet<string>(),
                resolvedMembershipId));
    }

    private sealed class FakeCurrentUserAccessor(Guid? companyId = null) : ICurrentUserAccessor
    {
        public Guid? AccountId { get; } = Guid.Parse("22222222-2222-2222-2222-222222222222");
        public Guid? MembershipId => AccountId;
        public string? Email => "user@example.com";
        public string? Fio => "Test User";
        public Guid? CompanyId { get; } = companyId ?? Guid.Parse("11111111-1111-1111-1111-111111111111");
        public string? Role => "Admin";
        public bool IsSuperAdmin => false;
        public bool IsAuthenticated => true;
        public IReadOnlyCollection<string> Permissions => [];
    }

    private sealed class FakeFeatureGuard : IWebPricesFeatureGuard
    {
        public Task EnsureAvailableAsync(RequestContext context, CancellationToken ct = default)
        {
            return Task.CompletedTask;
        }
    }

    private sealed class FakeProductReader(IReadOnlyCollection<WebPriceProduct> products) : IWebPriceProductReader
    {
        public Task<IReadOnlyCollection<WebPriceProduct>> ReadAsync(
            Stream source,
            WebPriceExcelReadOptions options,
            CancellationToken ct = default)
        {
            return Task.FromResult(products);
        }
    }

    private sealed class FakeStorage : IFileStorageService
    {
        public List<SaveCall> Saves { get; } = [];

        public List<GetCall> Gets { get; } = [];

        public Task<string> PutObjectAsync(
            string bucketName,
            string objectName,
            Stream fileStream,
            string contentType,
            CancellationToken cancellationToken)
        {
            Saves.Add(new SaveCall(bucketName, objectName, contentType));
            return Task.FromResult("etag");
        }

        public Task<Stream> GetObjectAsync(
            string bucketName,
            string objectName,
            CancellationToken cancellationToken)
        {
            Gets.Add(new GetCall(bucketName, objectName));
            return Task.FromResult<Stream>(new MemoryStream([9, 8, 7]));
        }

        public Task<string> PresignedGetObjectAsync(
            string bucketName,
            string objectName,
            int expirySeconds,
            CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

        public Task MakeBucketAsync(string bucketName, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }

        public Task RemoveObjectAsync(string bucketName, string objectName, CancellationToken cancellationToken = default)
        {
            throw new NotSupportedException();
        }
    }

    private sealed record SaveCall(string BucketName, string ObjectName, string ContentType);

    private sealed record GetCall(string BucketName, string ObjectName);

    private sealed class FakeResultWriter : IWebPriceResultWriter
    {
        public bool WasCalled { get; private set; }

        public IReadOnlyCollection<WebPriceItemResult> LastResults { get; private set; } = [];

        public Task WriteAsync(
            Stream source,
            Stream destination,
            IReadOnlyCollection<WebPriceItemResult> results,
            WebPriceExcelWriteOptions options,
            CancellationToken ct = default)
        {
            WasCalled = true;
            LastResults = results;
            destination.WriteByte(1);
            return Task.CompletedTask;
        }
    }

    private sealed class FakeSearchProvider(IReadOnlyCollection<WebSearchLink> links) : IWebSearchProvider
    {
        public int SearchCalls { get; private set; }

        public Task<IReadOnlyCollection<WebSearchLink>> SearchAsync(
            string query,
            int limit,
            CancellationToken ct = default)
        {
            SearchCalls++;
            return Task.FromResult((IReadOnlyCollection<WebSearchLink>)links.Take(limit).ToArray());
        }
    }

    private sealed class FakeSearchModeResolver(WebPriceSearchMode searchMode) : IWebPriceSearchModeResolver
    {
        public WebPriceSearchMode Resolve()
        {
            return searchMode;
        }
    }

    private sealed class FakeQueryResultStrategyResolver(IWebPriceQueryResultProcessingStrategy strategy)
        : IWebPriceQueryResultProcessingStrategyResolver
    {
        public IWebPriceQueryResultProcessingStrategy Resolve(WebPriceSearchMode mode)
        {
            Assert.Equal(strategy.Mode, mode);
            return strategy;
        }
    }

    private sealed class FakeQueryResultProcessingStrategy(WebPriceSearchMode mode) : IWebPriceQueryResultProcessingStrategy
    {
        public WebPriceSearchMode Mode { get; } = mode;

        public WebPriceJob? Job { get; private set; }

        public WebPriceQueryResult? QueryResult { get; private set; }

        public Task ProcessAsync(
            WebPriceJob job,
            WebPriceQueryResult queryResult,
            CancellationToken ct = default)
        {
            Job = job;
            QueryResult = queryResult;
            return Task.CompletedTask;
        }
    }

    private static SyncWebPriceJobProcessingStrategy CreateSyncStrategy(
        IClock clock,
        WebPriceJob job,
        IWebPriceJobRepository repository,
        IWebPricesUnitOfWork unitOfWork,
        IWebSearchProvider searchProvider,
        IWebPagePriceExtractor pagePriceExtractor)
    {
        return new SyncWebPriceJobProcessingStrategy(
            clock,
            repository,
            unitOfWork,
            searchProvider,
            new InlineLinksReadyPublisher(clock, unitOfWork, pagePriceExtractor),
            NullLogger<SyncWebPriceJobProcessingStrategy>.Instance);
    }

    private static WebPriceJob CreateDeferredJob(DateTime createdAt)
    {
        return WebPriceJob.Create(
            Guid.Parse("11111111-1111-1111-1111-111111111111"),
            AuditInfo.Create(Guid.Parse("22222222-2222-2222-2222-222222222222"), createdAt),
            "products.xlsx",
            "web-prices/source.xlsx",
            7,
            "Товар",
            searchMode: WebPriceSearchMode.Deferred);
    }

    private static WebPriceQueryResult AttachWaitingQueryResult(
        WebPriceJob job,
        WebPriceJobItem item,
        DateTime now)
    {
        var queryResult = job.QueryResults.Single(x => x.Id == item.QueryResultId);
        queryResult.StartProcessing(now.AddSeconds(-10));
        queryResult.MarkSubmitted("operation-1", now.AddSeconds(-9), now.AddSeconds(-1));
        job.SyncItemsFromQueryResult(queryResult.Id);

        return queryResult;
    }

    private sealed class FakeExtractor(
        IReadOnlyDictionary<string, WebPagePriceExtractionResult> results)
        : IWebPagePriceExtractor
    {
        public Task<WebPagePriceExtractionResult> ExtractAsync(
            string url,
            CancellationToken ct = default)
        {
            return Task.FromResult(results[url]);
        }
    }

    private sealed class FakeLinksReadyPublisher : IWebPriceLinksReadyPublisher
    {
        public List<LinksReadyCall> Calls { get; } = [];

        public Task PublishAsync(
            WebPriceJob job,
            WebPriceQueryResult queryResult,
            IReadOnlyCollection<WebSearchLink> links,
            CancellationToken ct = default)
        {
            queryResult.MarkLinksReady(
                System.Text.Json.JsonSerializer.Serialize(links, new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web)),
                DateTime.UtcNow);
            job.SyncItemsFromQueryResult(queryResult.Id);
            Calls.Add(new LinksReadyCall(job.Id, queryResult.Id, links));
            return Task.CompletedTask;
        }
    }

    private sealed class InlineLinksReadyPublisher(
        IClock clock,
        IWebPricesUnitOfWork unitOfWork,
        IWebPagePriceExtractor pagePriceExtractor)
        : IWebPriceLinksReadyPublisher
    {
        public async Task PublishAsync(
            WebPriceJob job,
            WebPriceQueryResult queryResult,
            IReadOnlyCollection<WebSearchLink> links,
            CancellationToken ct = default)
        {
            queryResult.MarkLinksReady(
                System.Text.Json.JsonSerializer.Serialize(links, new System.Text.Json.JsonSerializerOptions(System.Text.Json.JsonSerializerDefaults.Web)),
                clock.UtcNow);
            queryResult.StartPageExtraction(clock.UtcNow);
            if (links.Count == 0)
            {
                queryResult.MarkNoLinks(clock.UtcNow);
                job.SyncItemsFromQueryResult(queryResult.Id);
                return;
            }

            var candidates = new List<WebPriceJobCandidate>();
            foreach (var link in links)
            {
                var extraction = await pagePriceExtractor.ExtractAsync(link.Url, ct);
                if (extraction.Price is > 0)
                {
                    candidates.Add(WebPriceJobCandidate.Create(
                        queryResult.Id,
                        extraction.Price.Value,
                        extraction.Name,
                        link.Domain,
                        link.Url,
                        link.Title,
                        extraction.Name,
                        extraction.Method));
                }
            }

            if (candidates.Count == 0)
                queryResult.MarkNoPriceFound(clock.UtcNow);
            else
                queryResult.MarkFound(candidates, clock.UtcNow);

            job.SyncItemsFromQueryResult(queryResult.Id);
            await unitOfWork.SaveChangesAsync(ct);
        }
    }

    private sealed record LinksReadyCall(
        Guid JobId,
        Guid QueryResultId,
        IReadOnlyCollection<WebSearchLink> Links);

    private sealed class FakeJobRepository : IWebPriceJobRepository
    {
        private readonly Queue<WebPriceJobStatus> _statuses = [];
        private readonly List<WebPriceJob> _jobs = [];

        public FakeJobRepository()
        {
        }

        public FakeJobRepository(WebPriceJob job)
        {
            Job = job;
            _jobs.Add(job);
        }

        public FakeJobRepository(params WebPriceJob[] jobs)
        {
            _jobs.AddRange(jobs);
            Job = jobs.FirstOrDefault();
        }

        public WebPriceJob? Job { get; private set; }

        public int GetByIdCalls { get; private set; }

        public int GetByIdWithItemsCalls { get; private set; }

        public void EnqueueStatuses(params WebPriceJobStatus[] statuses)
        {
            foreach (var status in statuses)
                _statuses.Enqueue(status);
        }

        public Task<WebPriceJob?> GetByIdAsync(Guid id, CancellationToken ct = default)
        {
            GetByIdCalls++;
            return Task.FromResult(_jobs.FirstOrDefault(x => x.Id == id));
        }

        public Task<WebPriceJob?> GetByIdWithItemsAsync(Guid id, CancellationToken ct = default)
        {
            GetByIdWithItemsCalls++;
            return GetByIdAsync(id, ct);
        }

        public Task<WebPriceJob?> GetByQueryResultIdWithItemsAsync(Guid queryResultId, CancellationToken ct = default)
        {
            GetByIdWithItemsCalls++;
            return Task.FromResult(_jobs.FirstOrDefault(x => x.QueryResults.Any(queryResult => queryResult.Id == queryResultId)));
        }

        public Task<IReadOnlyCollection<WebPriceJob>> ListByCompanyAsync(Guid companyId, CancellationToken ct = default)
        {
            return Task.FromResult<IReadOnlyCollection<WebPriceJob>>(
                _jobs
                    .Where(x => x.CompanyId == companyId)
                    .OrderByDescending(x => x.AuditInfo.CreatedAt)
                    .ToArray());
        }

        public Task<WebPriceJobStatus?> GetStatusAsync(Guid id, CancellationToken ct = default)
        {
            if (Job?.Id != id)
                return Task.FromResult<WebPriceJobStatus?>(null);

            if (_statuses.TryDequeue(out var status))
                return Task.FromResult<WebPriceJobStatus?>(status);

            return Task.FromResult<WebPriceJobStatus?>(Job.Status);
        }

        public Task<IReadOnlyCollection<Guid>> ListFinalizableJobIdsAsync(CancellationToken ct = default)
        {
            return Task.FromResult<IReadOnlyCollection<Guid>>(
                _jobs
                    .Where(x => !x.IsTerminal
                        && x.TotalItems > 0
                        && x.CanBeCompleted)
                    .Select(x => x.Id)
                    .ToArray());
        }

        public Task<WebPriceJob?> GetFinalizableByIdForUpdateAsync(Guid id, CancellationToken ct = default)
        {
            return Task.FromResult(_jobs.FirstOrDefault(x =>
                x.Id == id
                && !x.IsTerminal
                && x.TotalItems > 0
                && x.CanBeCompleted));
        }

        public Task<IReadOnlyCollection<WebPriceItemResult>> ListItemResultsAsync(
            Guid jobId,
            CancellationToken ct = default)
        {
            var job = _jobs.FirstOrDefault(x => x.Id == jobId);
            return Task.FromResult<IReadOnlyCollection<WebPriceItemResult>>(
                job is null
                    ? []
                    : job.GetItemsInProcessingOrder()
                        .Select(item =>
                        {
                            var queryResult = job.QueryResults.Single(x => x.Id == item.QueryResultId);
                            var candidates = queryResult.Candidates
                                .OrderByDescending(candidate => candidate.SourcePriority)
                                .ThenBy(candidate => candidate.UnitPrice)
                                .ThenBy(candidate => candidate.SourceDomain, StringComparer.OrdinalIgnoreCase)
                                .ThenBy(candidate => candidate.SourceUrl, StringComparer.OrdinalIgnoreCase)
                                .Select(candidate => new WebPriceCandidate
                                {
                                    Query = queryResult.Query,
                                    UnitPrice = candidate.UnitPrice,
                                    Currency = candidate.Currency,
                                    Unit = candidate.Unit,
                                    SourcePrice = candidate.SourcePrice,
                                    SourceCurrency = candidate.SourceCurrency,
                                    SourceUnit = candidate.SourceUnit,
                                    ConversionFactor = candidate.ConversionFactor,
                                    SourceName = candidate.SourceName,
                                    SourceDomain = candidate.SourceDomain,
                                    SourceUrl = candidate.SourceUrl,
                                    SearchTitle = candidate.SearchTitle,
                                    ExtractedProductName = candidate.ExtractedProductName,
                                    ExtractionMethod = candidate.ExtractionMethod,
                                    SourcePriority = candidate.SourcePriority,
                                    SourcePriorityReason = candidate.SourcePriorityReason
                                })
                                .ToArray();
                            return new WebPriceItemResult
                            {
                                RowNumber = item.RowNumber,
                                ProductId = item.ProductId,
                                Query = queryResult.Query,
                                Status = item.Status,
                                Error = item.Error,
                                Candidates = candidates
                            };
                        })
                        .ToArray());
        }

        public Task AddAsync(WebPriceJob job, CancellationToken ct = default)
        {
            Job = job;
            _jobs.Add(job);
            return Task.CompletedTask;
        }

        public void Update(WebPriceJob job)
        {
            Job = job;
            if (_jobs.All(x => x.Id != job.Id))
                _jobs.Add(job);
        }

        public Task<bool> ExistsAsync(Guid id, CancellationToken ct = default)
        {
            return Task.FromResult(_jobs.Any(x => x.Id == id));
        }
    }

    private sealed class FakeDeferredSearchProvider : IDeferredWebSearchProvider
    {
        private readonly Queue<DeferredSearchResult> _results = [];

        public IReadOnlyCollection<DeferredSearchResult> Results
        {
            init
            {
                foreach (var result in value)
                    _results.Enqueue(result);
            }
        }

        public int PollCalls { get; private set; }

        public Task<DeferredSearchSubmission> SubmitDeferredAsync(
            string query,
            int limit,
            CancellationToken ct = default)
        {
            throw new NotSupportedException();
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

    private sealed class FakeUnitOfWork : IWebPricesUnitOfWork
    {
        public int SaveCalls { get; private set; }

        public Task<int> SaveChangesAsync(CancellationToken ct = default)
        {
            SaveCalls++;
            return Task.FromResult(1);
        }

        public Task<Core.CPQ.Framework.Persistence.IUnitOfWorkTransaction> BeginTransactionAsync(CancellationToken ct = default)
        {
            return Task.FromResult<Core.CPQ.Framework.Persistence.IUnitOfWorkTransaction>(new FakeTransaction());
        }
    }

    private sealed class FakeTransaction : Core.CPQ.Framework.Persistence.IUnitOfWorkTransaction
    {
        public Task CommitAsync(CancellationToken ct = default)
        {
            return Task.CompletedTask;
        }

        public Task RollbackAsync(CancellationToken ct = default)
        {
            return Task.CompletedTask;
        }

        public ValueTask DisposeAsync()
        {
            return ValueTask.CompletedTask;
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
            Messages.Add(new OutboxCall(exchange, routingKey, message));
            return Task.CompletedTask;
        }
    }

    private sealed record OutboxCall(string Exchange, string RoutingKey, RabbitMqMessage Message);

    private sealed class FakeMembershipDirectoryService(MemberDto? user) : IMembershipDirectoryService
    {
        public Task<MemberDto?> GetByIdAsync(Guid membershipId, CancellationToken ct = default)
        {
            return Task.FromResult(user?.Id == membershipId ? user : null);
        }

        public Task<MemberDto?> GetByIdAsync(CompanyContext company, Guid membershipId, CancellationToken ct = default)
        {
            return GetByIdAsync(membershipId, ct);
        }

        public Task<bool> CanAssignAsync(RequestContext context, Guid membershipId, CancellationToken ct = default)
        {
            throw new NotSupportedException();
        }

        public Task<Dictionary<Guid, string>> GetNamesByIdsAsync(
            CompanyContext company,
            IReadOnlyCollection<Guid> membershipIds,
            CancellationToken ct = default)
        {
            throw new NotSupportedException();
        }
    }
}
