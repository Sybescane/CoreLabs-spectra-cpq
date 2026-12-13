using Core.CPQ.Framework.Bus.RabbitMq.Services;
using Core.CPQ.Framework.Common.Time;
using Core.CPQ.WebPrices.Application.Persistence;
using Core.CPQ.WebPrices.Contract.Messages;
using Microsoft.Extensions.Logging;
using Quartz;

namespace Core.CPQ.WebPrices.Worker.Schedulers;

/// <summary>
/// Фоновая задача WebPrices, выполняемая планировщиком.
/// </summary>
internal sealed class WebPriceJobFinalizationJob(
    IClock clock,
    IWebPriceJobRepository repository,
    IRabbitPublisher publisher,
    ILogger<WebPriceJobFinalizationJob> logger)
    : IJob
{
    /// <summary>
    /// Выполняет фоновую задачу WebPrices по расписанию.
    /// </summary>
    public async Task Execute(IJobExecutionContext context)
    {
        try
        {
            var jobIds = await repository.ListFinalizableJobIdsAsync(context.CancellationToken);

            foreach (var jobId in jobIds)
            {
                context.CancellationToken.ThrowIfCancellationRequested();
                await publisher.PublishAsync(
                    new WebPriceJobFinalizationRequested(jobId, clock.UtcNow) { CorrelationId = jobId },
                    publish =>
                    {
                        publish.Exchange = WebPricesRabbitMqTopology.Exchange;
                        publish.RoutingKey = WebPricesRabbitMqTopology.JobFinalizationRequestedRoutingKey;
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
            logger.LogError(ex, "Web price job finalization Quartz job failed.");
        }
    }
}
