using Core.CPQ.Framework.Bus.RabbitMq.Services;
using Core.CPQ.Framework.Common.Time;
using Core.CPQ.WebPrices.Application.Persistence;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Quartz;

namespace Core.CPQ.WebPrices.Worker.Outbox;

/// <summary>
/// Фоновая задача WebPrices, выполняемая планировщиком.
/// </summary>
[DisallowConcurrentExecution]
internal sealed class WebPricesOutboxPublisherJob(
    IWebPricesOutboxPublisherRepository repository,
    IWebPricesUnitOfWork unitOfWork,
    IRabbitMQService bus,
    IClock clock,
    IOptions<WebPricesOutboxPublisherOptions> options,
    ILogger<WebPricesOutboxPublisherJob> logger)
    : IJob
{
    /// <summary>
    /// Выполняет фоновую задачу WebPrices по расписанию.
    /// </summary>
    public async Task Execute(IJobExecutionContext context)
    {
        var currentOptions = options.Value;
        if (!currentOptions.Enabled)
            return;

        try
        {
            await PublishDueOutboxMessagesAsync(currentOptions, context.CancellationToken);
        }
        catch (OperationCanceledException) when (context.CancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception ex)
        {
            logger.LogError(ex, "WebPrices outbox publisher job failed.");
        }
    }

    private async Task PublishDueOutboxMessagesAsync(
        WebPricesOutboxPublisherOptions currentOptions,
        CancellationToken ct)
    {
        var now = clock.UtcNow;
        var batchSize = GetBatchSize(currentOptions);
        await using var transaction = await unitOfWork.BeginTransactionAsync(ct);
        var messages = await repository.AcquireDueMessagesAsync(now, batchSize, ct);

        foreach (var message in messages)
        {
            ct.ThrowIfCancellationRequested();
            await PublishMessageAsync(currentOptions, message, ct);
        }

        await unitOfWork.SaveChangesAsync(ct);
        await transaction.CommitAsync(ct);
    }

    private async Task PublishMessageAsync(
        WebPricesOutboxPublisherOptions currentOptions,
        WebPricesOutboxPublishMessage message,
        CancellationToken ct)
    {
        try
        {
            await bus.PublishJsonAsync(
                message.Exchange,
                message.RoutingKey,
                message.Payload,
                message.MessageId.ToString("D"),
                null,
                null,
                message.Persistent,
                ct);

            repository.MarkPublished(message.Id, clock.UtcNow);
        }
        catch (Exception ex) when (ex is not OperationCanceledException)
        {
            var nextAttemptAt = clock.UtcNow.Add(GetRetryDelay(currentOptions, message.PublishAttempts));
            repository.MarkPublishFailed(message.Id, ex.Message, nextAttemptAt);

            logger.LogWarning(
                ex,
                "WebPrices outbox message publish failed. OutboxMessageId={OutboxMessageId}, MessageId={MessageId}, RoutingKey={RoutingKey}, NextAttemptAt={NextAttemptAt}",
                message.Id,
                message.MessageId,
                message.RoutingKey,
                nextAttemptAt);
        }
    }

    private static int GetBatchSize(WebPricesOutboxPublisherOptions currentOptions)
    {
        return currentOptions.BatchSize > 0 ? currentOptions.BatchSize : 100;
    }

    private static TimeSpan GetRetryDelay(
        WebPricesOutboxPublisherOptions currentOptions,
        int previousAttempts)
    {
        var initialDelay = currentOptions.InitialRetryDelay > TimeSpan.Zero
            ? currentOptions.InitialRetryDelay
            : TimeSpan.FromSeconds(5);
        var maxDelay = currentOptions.MaxRetryDelay > TimeSpan.Zero
            ? currentOptions.MaxRetryDelay
            : TimeSpan.FromMinutes(5);
        var multiplier = 1 << Math.Min(previousAttempts, 6);
        var ticks = initialDelay.Ticks * multiplier;

        return TimeSpan.FromTicks(Math.Min(ticks, maxDelay.Ticks));
    }
}
