using Core.CPQ.Framework.Common.Exceptions;

namespace Core.CPQ.WebPrices.Infrastructure.Persistence.Outbox;

/// <summary>
/// EF-сущность outbox-сообщения WebPrices, ожидающего публикации в RabbitMQ.
/// </summary>
public sealed class WebPriceOutboxMessage
{
    private WebPriceOutboxMessage()
    {
    }

    /// <summary>
    /// Идентификатор сущности или сообщения.
    /// </summary>
    public Guid Id { get; private set; }

    /// <summary>
    /// Идентификатор сообщения для публикации.
    /// </summary>
    public Guid MessageId { get; private set; }

    /// <summary>
    /// RabbitMQ exchange для публикации сообщения.
    /// </summary>
    public string Exchange { get; private set; } = string.Empty;

    /// <summary>
    /// RabbitMQ routing key для публикации сообщения.
    /// </summary>
    public string RoutingKey { get; private set; } = string.Empty;

    /// <summary>
    /// CLR-тип сообщения, сохраненного в outbox.
    /// </summary>
    public string MessageType { get; private set; } = string.Empty;

    /// <summary>
    /// CLR-тип сообщения, сериализованного в outbox.
    /// </summary>
    public string ClrType { get; private set; } = string.Empty;

    /// <summary>
    /// JSON payload сообщения, сериализованного в outbox.
    /// </summary>
    public string Payload { get; private set; } = string.Empty;

    /// <summary>
    /// Признак durable-публикации RabbitMQ-сообщения.
    /// </summary>
    public bool Persistent { get; private set; }

    /// <summary>
    /// Дата и время создания записи.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Дата и время, когда outbox-сообщение доступно для публикации.
    /// </summary>
    public DateTime AvailableAt { get; private set; }

    /// <summary>
    /// Дата и время успешной публикации outbox-сообщения.
    /// </summary>
    public DateTime? PublishedAt { get; private set; }

    /// <summary>
    /// Количество попыток публикации outbox-сообщения.
    /// </summary>
    public int PublishAttempts { get; private set; }

    /// <summary>
    /// Последняя ошибка задачи.
    /// </summary>
    public string LastError { get; private set; } = string.Empty;

    /// <summary>
    /// Создает доменную сущность WebPrices с проверкой инвариантов.
    /// </summary>
    public static WebPriceOutboxMessage Create(
        Guid messageId,
        string exchange,
        string routingKey,
        string messageType,
        string clrType,
        string payload,
        bool persistent,
        DateTime createdAt,
        DateTime? availableAt = null)
    {
        if (messageId == Guid.Empty)
            throw new DomainException("MessageId is required.");

        if (string.IsNullOrWhiteSpace(routingKey))
            throw new DomainException("RoutingKey is required.");

        if (string.IsNullOrWhiteSpace(messageType))
            throw new DomainException("MessageType is required.");

        if (string.IsNullOrWhiteSpace(clrType))
            throw new DomainException("ClrType is required.");

        if (string.IsNullOrWhiteSpace(payload))
            throw new DomainException("Payload is required.");

        return new WebPriceOutboxMessage
        {
            Id = Guid.NewGuid(),
            MessageId = messageId,
            Exchange = exchange ?? string.Empty,
            RoutingKey = routingKey,
            MessageType = messageType,
            ClrType = clrType,
            Payload = payload,
            Persistent = persistent,
            CreatedAt = createdAt,
            AvailableAt = availableAt ?? createdAt
        };
    }

    /// <summary>
    /// Отмечает outbox-сообщение успешно опубликованным.
    /// </summary>
    public void MarkPublished(DateTime publishedAt)
    {
        PublishedAt = publishedAt;
        LastError = string.Empty;
    }

    /// <summary>
    /// Фиксирует ошибку публикации и планирует следующую попытку.
    /// </summary>
    public void MarkPublishFailed(string error, DateTime nextAttemptAt)
    {
        PublishAttempts++;
        AvailableAt = nextAttemptAt;
        LastError = error ?? string.Empty;
    }
}
