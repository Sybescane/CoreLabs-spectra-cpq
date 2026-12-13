using System.Diagnostics.Metrics;

namespace Core.CPQ.Framework.Bus.RabbitMq.Diagnostics;

internal static class RabbitMqDiagnostics
{
    private static readonly Meter Meter = new("Core.CPQ.Framework.Bus.RabbitMq");

    public static readonly Counter<long> Consumed = Meter.CreateCounter<long>("rabbit_consumed_total");
    public static readonly Counter<long> Succeeded = Meter.CreateCounter<long>("rabbit_succeeded_total");
    public static readonly Counter<long> Failed = Meter.CreateCounter<long>("rabbit_failed_total");
    public static readonly Counter<long> Retried = Meter.CreateCounter<long>("rabbit_retried_total");
    public static readonly Counter<long> DeadLettered = Meter.CreateCounter<long>("rabbit_dlq_total");
    public static readonly Counter<long> DeserializationFailed = Meter.CreateCounter<long>("rabbit_deserialization_failed_total");
    public static readonly Histogram<double> ProcessingDuration = Meter.CreateHistogram<double>("rabbit_processing_duration_ms");

    public static KeyValuePair<string, object?>[] Tags(
        string queue,
        Type messageType,
        Type consumerType)
    {
        return
        [
            new("queue", queue),
            new("message_type", messageType.Name),
            new("consumer", consumerType.Name)
        ];
    }
}
