using Core.CPQ.Framework.Bus.RabbitMq.Messages;

namespace Core.CPQ.WebPrices.Contract.Messages;

/// <summary>
/// RabbitMQ-сообщение WebPrices pipeline.
/// </summary>
public sealed record WebPriceJobFinalizationRequested(
    Guid JobId,
    DateTime OccurredAt) : RabbitMqMessage;
