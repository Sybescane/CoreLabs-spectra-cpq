using Core.CPQ.Framework.Common;
using Core.CPQ.Framework.Common.Exceptions;

namespace Core.CPQ.WebPrices.Domain.Jobs;

/// <summary>
/// Сохраненный набор ссылок поисковой выдачи для строки WebPrices-задачи.
/// </summary>
public sealed class WebPriceSearchLinks : DomainEntity
{
    private WebPriceSearchLinks()
    {
    }

    /// <summary>
    /// Идентификатор WebPrices-задачи.
    /// </summary>
    public Guid JobId { get; private set; }

    /// <summary>
    /// Идентификатор строки WebPrices-задачи.
    /// </summary>
    public Guid JobItemId { get; private set; }

    /// <summary>
    /// JSON со ссылками поисковой выдачи.
    /// </summary>
    public string LinksJson { get; private set; } = "[]";

    /// <summary>
    /// Дата и время создания записи.
    /// </summary>
    public DateTime CreatedAt { get; private set; }

    /// <summary>
    /// Дата и время последнего обновления записи.
    /// </summary>
    public DateTime UpdatedAt { get; private set; }

    /// <summary>
    /// Создает доменную сущность WebPrices с проверкой инвариантов.
    /// </summary>
    public static WebPriceSearchLinks Create(
        Guid jobId,
        Guid jobItemId,
        string linksJson,
        DateTime createdAt)
    {
        if (jobId == Guid.Empty)
            throw new DomainException("JobId is required.");

        if (jobItemId == Guid.Empty)
            throw new DomainException("JobItemId is required.");

        return new WebPriceSearchLinks
        {
            Id = Guid.NewGuid(),
            JobId = jobId,
            JobItemId = jobItemId,
            LinksJson = string.IsNullOrWhiteSpace(linksJson) ? "[]" : linksJson,
            CreatedAt = createdAt,
            UpdatedAt = createdAt
        };
    }

    /// <summary>
    /// Выполняет операцию Replace Links.
    /// </summary>
    public void ReplaceLinks(string linksJson, DateTime updatedAt)
    {
        LinksJson = string.IsNullOrWhiteSpace(linksJson) ? "[]" : linksJson;
        UpdatedAt = updatedAt;
    }
}
