namespace Core.CPQ.WebPrices.Worker.Outbox;

/// <summary>
/// Настройки поведения компонента WebPrices.
/// </summary>
public sealed class WebPricesOutboxPublisherOptions
{
    /// <summary>
    /// Включает или отключает фоновую операцию/consumer.
    /// </summary>
    public bool Enabled { get; set; } = true;

    /// <summary>
    /// Размер пачки обрабатываемых записей.
    /// </summary>
    public int BatchSize { get; set; } = 100;

    /// <summary>
    /// Интервал опроса outbox publisher-а.
    /// </summary>
    public TimeSpan PollInterval { get; set; } = TimeSpan.FromSeconds(1);

    /// <summary>
    /// Начальная задержка повторной публикации outbox-сообщения.
    /// </summary>
    public TimeSpan InitialRetryDelay { get; set; } = TimeSpan.FromSeconds(5);

    /// <summary>
    /// Максимальная задержка повторной публикации outbox-сообщения.
    /// </summary>
    public TimeSpan MaxRetryDelay { get; set; } = TimeSpan.FromMinutes(5);
}
