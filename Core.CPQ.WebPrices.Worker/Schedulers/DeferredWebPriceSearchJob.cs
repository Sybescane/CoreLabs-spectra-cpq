using Core.CPQ.Framework.Common.Time;
using Core.CPQ.Framework.Bus.RabbitMq.Services;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Application.PriceSearch;
using Core.CPQ.WebPrices.Contract.Messages;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Quartz;

namespace Core.CPQ.WebPrices.Worker.Schedulers;

/// <summary>
/// Фоновая задача WebPrices, выполняемая планировщиком.
/// </summary>
internal sealed class DeferredWebPriceSearchJob(
    IClock clock,
    IWebPriceQueryResultRepository repository,
    IRabbitPublisher publisher,
    IOptions<WebPriceSearchProcessingOptions> options,
    ILogger<DeferredWebPriceSearchJob> logger)
    : IJob
{
    /// <summary>
    /// Выполняет фоновую задачу WebPrices по расписанию.
    /// </summary>
    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            var queryResultIds = await repository.ListDueQueryResultIdsAsync(
                clock.UtcNow,
                options.Value.MaxDeferredPollsPerRun,
                context.CancellationToken);

            foreach (var queryResultId in queryResultIds)
            {
                context.CancellationToken.ThrowIfCancellationRequested();
                await publisher.PublishAsync(
                    new WebPriceQueryResultPollRequested(queryResultId, clock.UtcNow),
                    publish =>
                    {
                        publish.Exchange = WebPricesRabbitMqTopology.Exchange;
                        publish.RoutingKey = WebPricesRabbitMqTopology.QueryResultPollRequestedRoutingKey;
                    },
                    context.CancellationToken);
            }
        }
        catch (OperationCanceledException) when (context.CancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "Deferred web price search Quartz job failed.");
        }
    }
}
