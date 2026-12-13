using Core.CPQ.Framework.Common.Time;
using CoreLabs.Cqrs;
using Core.CPQ.Framework.FileStorage.Interfaces;
using Core.CPQ.WebPrices.Application.Jobs;
using Core.CPQ.WebPrices.Application.Metrics;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Application.PriceSearch;
using Core.CPQ.WebPrices.Contract.Commands;
using Core.CPQ.WebPrices.Contract.Messages;
using Core.CPQ.WebPrices.Domain.Jobs;
using Core.CPQ.WebPrices.Domain.PriceSearch;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.WebPrices.Application.Handlers;

/// <summary>
/// Обрабатывает команду ExtractWebPriceJobItems в пайплайне WebPrices.
/// </summary>
internal sealed class ExtractWebPriceJobItemsCommandHandler(
    IClock clock,
    IWebPriceJobRepository repository,
    IWebPricesUnitOfWork unitOfWork,
    IFileStorageService fileStorage,
    IWebPriceProductReader productReader,
    IWebPricesOutbox outbox,
    ILogger<ExtractWebPriceJobItemsCommandHandler> logger,
    IWebPricesMetrics? metrics = null)
    : ICommandHandler<ExtractWebPriceJobItemsCommand>
{
    private const int SaveBatchSize = 500;

    /// <summary>
    /// Выполняет обработку CQRS-команды или запроса WebPrices.
    /// </summary>
    public async Task Handle(ExtractWebPriceJobItemsCommand command, CancellationToken ct = default)
    {
        var job = await repository.GetByIdWithItemsAsync(command.JobId, ct)
                  ?? throw new InvalidOperationException("Web price job not found.");

        if (job.IsTerminal)
            return;

        job.Start(clock.UtcNow);
        repository.Update(job);
        await unitOfWork.SaveChangesAsync(ct);

        try
        {
            await ExtractItemsAsync(job, ct);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogWarning(ex, "Web price job {JobId} was marked as failed during items extraction", job.Id);

            job.Fail(ex.Message, clock.UtcNow);
            await unitOfWork.SaveChangesAsync(CancellationToken.None);
        }
    }

    private async Task ExtractItemsAsync(WebPriceJob job, CancellationToken ct)
    {
        await using var sourceExcel = await fileStorage.GetObjectAsync(
            WebPricesStorageNames.BucketName,
            job.SourceObjectName,
            ct);

        var products = await productReader.ReadAsync(
            sourceExcel,
            new WebPriceExcelReadOptions
            {
                ProductColumn = job.ProductColumn
            },
            ct);

        var existingRows = job.Items
            .Select(x => x.RowNumber)
            .ToHashSet();
        var knownQueryResultIds = job.QueryResults
            .Select(x => x.Id)
            .ToHashSet();
        var pendingChanges = 0;

        foreach (var product in products.InRowOrder())
        {
            if (!existingRows.Add(product.RowNumber))
                continue;

            var item = job.AddItem(product.RowNumber, product.ProductId, product.Query, clock.UtcNow);
            var queryResult = job.QueryResults.First(x => x.Id == item.QueryResultId);
            if (queryResult.Status == WebPriceItemStatus.Pending && knownQueryResultIds.Add(queryResult.Id))
            {
                await outbox.AddAsync(
                    WebPricesRabbitMqTopology.Exchange,
                    WebPricesRabbitMqTopology.QueryResultProcessingRequestedRoutingKey,
                    new WebPriceQueryResultProcessingRequested(job.Id, queryResult.Id, clock.UtcNow)
                    {
                        CorrelationId = job.Id
                    },
                    ct: ct);
            }

            pendingChanges++;
            if (pendingChanges < SaveBatchSize)
                continue;

            await unitOfWork.SaveChangesAsync(ct);
            pendingChanges = 0;
        }

        if (pendingChanges > 0)
            await unitOfWork.SaveChangesAsync(ct);

        metrics?.RecordJobItemsExtracted(job.SearchMode, job.TotalItems);
    }
}
