using Core.CPQ.WebPrices.Application.Persistence;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Outbox;

/// <summary>
/// EF Core repository WebPrices: инкапсулирует выборки и сохранение агрегатов модуля.
/// </summary>
internal sealed class EfWebPricesOutboxPublisherRepository(WebPricesDbContext dbContext)
    : IWebPricesOutboxPublisherRepository
{
    /// <summary>
    /// Захватывает due outbox-сообщения для публикации с row-level locking.
    /// </summary>
    public async Task<IReadOnlyCollection<WebPricesOutboxPublishMessage>> AcquireDueMessagesAsync(
        DateTime now,
        int batchSize,
        CancellationToken ct = default)
    {
        if (batchSize <= 0)
            return [];

        var messages = await dbContext.WebPriceOutboxMessages
            .FromSqlInterpolated($"""
                SELECT *
                FROM web_price_outbox_messages
                WHERE "PublishedAt" IS NULL
                  AND "AvailableAt" <= {now}
                ORDER BY "AvailableAt", "CreatedAt"
                LIMIT {batchSize}
                FOR UPDATE SKIP LOCKED
                """)
            .ToArrayAsync(ct);

        return messages
            .Select(message => new WebPricesOutboxPublishMessage(
                message.Id,
                message.MessageId,
                message.Exchange,
                message.RoutingKey,
                message.Payload,
                message.Persistent,
                message.PublishAttempts))
            .ToArray();
    }

    /// <summary>
    /// Отмечает outbox-сообщение успешно опубликованным.
    /// </summary>
    public void MarkPublished(Guid outboxMessageId, DateTime publishedAt)
    {
        GetTrackedMessage(outboxMessageId).MarkPublished(publishedAt);
    }

    /// <summary>
    /// Фиксирует ошибку публикации и планирует следующую попытку.
    /// </summary>
    public void MarkPublishFailed(Guid outboxMessageId, string error, DateTime nextAttemptAt)
    {
        GetTrackedMessage(outboxMessageId).MarkPublishFailed(error, nextAttemptAt);
    }

    private WebPriceOutboxMessage GetTrackedMessage(Guid outboxMessageId)
    {
        return dbContext.ChangeTracker
            .Entries<WebPriceOutboxMessage>()
            .Select(x => x.Entity)
            .FirstOrDefault(x => x.Id == outboxMessageId)
            ?? throw new InvalidOperationException($"WebPrices outbox message '{outboxMessageId}' was not acquired in the current transaction.");
    }
}
