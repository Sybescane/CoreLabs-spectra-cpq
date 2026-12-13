namespace Core.CPQ.WebPrices.Application.Persistence;

/// <summary>
/// Проекция outbox-сообщения, подготовленная для публикации worker-ом.
/// </summary>
public sealed record WebPricesOutboxPublishMessage(
    Guid Id,
    Guid MessageId,
    string Exchange,
    string RoutingKey,
    string Payload,
    bool Persistent,
    int PublishAttempts);
