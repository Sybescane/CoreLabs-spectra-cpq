namespace Core.CPQ.Framework.Bus.RabbitMq.Consumers;

public sealed class RabbitConsumerOptions
{
    public string QueueName { get; set; } = string.Empty;

    public string ExchangeName { get; set; } = string.Empty;

    public string ExchangeType { get; set; } = RabbitMQ.Client.ExchangeType.Direct;

    public string? RoutingKey { get; set; }

    public bool Durable { get; set; } = true;

    public ushort PrefetchCount { get; set; } = 10;

    public int MaxConcurrency { get; set; } = 1;

    public int MaxAttempts { get; set; } = 5;

    public TimeSpan RetryDelay { get; set; } = TimeSpan.FromSeconds(30);

    public List<TimeSpan> RetryDelays { get; set; } = [];

    public string? RetryQueueName { get; set; }

    public string? DeadLetterQueueName { get; set; }

    public bool Enabled { get; set; } = true;

    internal string GetRoutingKey()
    {
        return string.IsNullOrWhiteSpace(RoutingKey)
            ? QueueName
            : RoutingKey;
    }

    internal string GetRetryQueueName(int attempt)
    {
        return string.IsNullOrWhiteSpace(RetryQueueName)
            ? GetRetryQueueNameByDelay(GetRetryDelay(attempt))
            : RetryQueueName;
    }

    internal string GetRetryQueueNameByDelay(TimeSpan delay)
    {
        return string.IsNullOrWhiteSpace(RetryQueueName)
            ? $"{QueueName}.retry.{GetRetryDelayNamePart(delay)}"
            : RetryQueueName;
    }

    internal string GetDeadLetterQueueName()
    {
        return string.IsNullOrWhiteSpace(DeadLetterQueueName)
            ? $"{QueueName}.dlq"
            : DeadLetterQueueName;
    }

    internal TimeSpan GetRetryDelay(int attempt)
    {
        if (RetryDelays.Count == 0)
            return RetryDelay;

        var index = Math.Clamp(attempt - 1, 0, RetryDelays.Count - 1);
        return RetryDelays[index];
    }

    private static string GetRetryDelayNamePart(TimeSpan delay)
    {
        if (delay.TotalSeconds >= 1)
            return $"{(int)delay.TotalSeconds}s";

        return $"{Math.Max(1, (int)delay.TotalMilliseconds)}ms";
    }
}
