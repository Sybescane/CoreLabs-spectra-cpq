namespace Core.CPQ.WebPrices.Application.Persistence;

/// <summary>
/// EF Core repository WebPrices: инкапсулирует выборки и сохранение агрегатов модуля.
/// </summary>
public interface IWebPricesOutboxPublisherRepository
{
    Task<IReadOnlyCollection<WebPricesOutboxPublishMessage>> AcquireDueMessagesAsync(
        DateTime now,
        int batchSize,
        CancellationToken ct = default);

    void MarkPublished(Guid outboxMessageId, DateTime publishedAt);

    void MarkPublishFailed(Guid outboxMessageId, string error, DateTime nextAttemptAt);
}
