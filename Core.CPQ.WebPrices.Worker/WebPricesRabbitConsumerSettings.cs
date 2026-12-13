namespace Core.CPQ.WebPrices.Worker;

/// <summary>
/// Настройки RabbitMQ consumers модуля WebPrices.
/// </summary>
internal sealed class WebPricesRabbitConsumerSettings
{
    /// <summary>
    /// Количество RabbitMQ-сообщений, которое consumer может предварительно получить.
    /// </summary>
    public ushort? PrefetchCount { get; set; }

    /// <summary>
    /// Максимальная параллельность обработки сообщений consumer-ом.
    /// </summary>
    public int? MaxConcurrency { get; set; }

    /// <summary>
    /// Максимальное количество попыток обработки сообщения.
    /// </summary>
    public int? MaxAttempts { get; set; }

    /// <summary>
    /// Базовая задержка повторной попытки.
    /// </summary>
    public TimeSpan? RetryDelay { get; set; }

    /// <summary>
    /// Последовательность задержек повторных попыток.
    /// </summary>
    public List<TimeSpan>? RetryDelays { get; set; }

    /// <summary>
    /// Включает или отключает фоновую операцию/consumer.
    /// </summary>
    public bool? Enabled { get; set; }
}
