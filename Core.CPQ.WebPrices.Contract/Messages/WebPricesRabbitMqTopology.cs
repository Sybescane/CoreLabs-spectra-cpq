namespace Core.CPQ.WebPrices.Contract.Messages;

/// <summary>
/// Имена exchange, routing keys и queues RabbitMQ для WebPrices pipeline.
/// </summary>
public static class WebPricesRabbitMqTopology
{
    /// <summary>
    /// RabbitMQ exchange для публикации сообщения.
    /// </summary>
    public const string Exchange = "web-prices.exchange";

    /// <summary>
    /// Queue, в которую публикуется запрос на извлечение строк из исходного Excel.
    /// </summary>
    public const string JobItemsExtractionRequestedQueue = "web-prices.job-items-extraction-requested";
    /// <summary>
    /// Routing key запроса на извлечение строк из исходного Excel.
    /// </summary>
    public const string JobItemsExtractionRequestedRoutingKey = "web-prices.job-items-extraction-requested";

    /// <summary>
    /// Queue, в которую публикуется запрос на обработку уникального результата запроса.
    /// </summary>
    public const string QueryResultProcessingRequestedQueue = "web-prices.query-result-processing-requested";
    /// <summary>
    /// Routing key запроса на обработку уникального результата запроса.
    /// </summary>
    public const string QueryResultProcessingRequestedRoutingKey = "web-prices.query-result-processing-requested";

    /// <summary>
    /// Queue, в которую публикуется запрос на опрос deferred query result.
    /// </summary>
    public const string QueryResultPollRequestedQueue = "web-prices.query-result-poll-requested";
    /// <summary>
    /// Routing key запроса на опрос deferred query result.
    /// </summary>
    public const string QueryResultPollRequestedRoutingKey = "web-prices.query-result-poll-requested";

    /// <summary>
    /// Queue события о готовности ссылок уникального запроса к page extraction.
    /// </summary>
    public const string QueryLinksReadyQueue = "web-prices.query-links-ready";
    /// <summary>
    /// Routing key события о готовности ссылок уникального запроса к page extraction.
    /// </summary>
    public const string QueryLinksReadyRoutingKey = "web-prices.query-links-ready";

    /// <summary>
    /// Queue запроса на финализацию WebPrices-задачи и запись итогового Excel.
    /// </summary>
    public const string JobFinalizationRequestedQueue = "web-prices.job-finalization-requested";
    /// <summary>
    /// Routing key запроса на финализацию WebPrices-задачи.
    /// </summary>
    public const string JobFinalizationRequestedRoutingKey = "web-prices.job-finalization-requested";
}
