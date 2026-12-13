using Core.CPQ.Framework.Common.Time;
using CoreLabs.Cqrs;
using Core.CPQ.WebPrices.Application.Metrics;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Application.PriceSearch.Strategies;
using Core.CPQ.WebPrices.Contract.Commands;
using Microsoft.Extensions.Logging;

namespace Core.CPQ.WebPrices.Application.Handlers;

/// <summary>
/// Обрабатывает команду ProcessWebPriceQueryResult в пайплайне WebPrices.
/// </summary>
internal sealed class ProcessWebPriceQueryResultCommandHandler(
    IClock clock,
    IWebPriceJobRepository jobRepository,
    IWebPricesUnitOfWork unitOfWork,
    IWebPriceQueryResultProcessingStrategyResolver strategyResolver,
    ILogger<ProcessWebPriceQueryResultCommandHandler> logger,
    IWebPricesMetrics? metrics = null)
    : ICommandHandler<ProcessWebPriceQueryResultCommand>
{
    /// <summary>
    /// Выполняет обработку CQRS-команды или запроса WebPrices.
    /// </summary>
    public async Task Handle(ProcessWebPriceQueryResultCommand command, CancellationToken ct = default)
    {
        var job = await jobRepository.GetByIdWithItemsAsync(command.JobId, ct)
                  ?? throw new InvalidOperationException("Web price job not found.");

        if (job.IsTerminal)
            return;

        var queryResult = job.QueryResults.FirstOrDefault(x => x.Id == command.QueryResultId)
                          ?? throw new InvalidOperationException("Web price query result not found.");
        if (queryResult.IsProcessed)
        {
            job.SyncItemsFromQueryResult(queryResult.Id);
            await unitOfWork.SaveChangesAsync(ct);
            return;
        }

        try
        {
            job.Start(clock.UtcNow);
            var strategy = strategyResolver.Resolve(job.SearchMode);
            await strategy.ProcessAsync(job, queryResult, ct);
        }
        catch (OperationCanceledException)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogWarning(
                ex,
                "Web price query result {QueryResultId} was marked as failed. JobId={JobId}",
                queryResult.Id,
                job.Id);

            queryResult.MarkSearchFailed(ex.Message, clock.UtcNow);
            job.SyncItemsFromQueryResult(queryResult.Id);
            await unitOfWork.SaveChangesAsync(CancellationToken.None);
            RecordCompletedItems(job, queryResult.Id);
        }
    }

    private void RecordCompletedItems(Core.CPQ.WebPrices.Domain.Jobs.WebPriceJob job, Guid queryResultId)
    {
        foreach (var item in job.Items.Where(x => x.QueryResultId == queryResultId && x.IsProcessed))
            metrics?.RecordItemCompleted(job.SearchMode, item);
    }
}
