namespace Core.CPQ.WebPrices.Contract.Responses;

/// <summary>
/// DTO ответа WebPrices API.
/// </summary>
public sealed record WebPriceJobSubmittedResponse
{
    /// <summary>
    /// Идентификатор WebPrices-задачи.
    /// </summary>
    public required Guid JobId { get; init; }

    /// <summary>
    /// URL для проверки статуса созданной задачи.
    /// </summary>
    public required string StatusUrl { get; init; }

    /// <summary>
    /// URL для скачивания результата созданной задачи.
    /// </summary>
    public required string ResultUrl { get; init; }
}
