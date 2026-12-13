using Core.CPQ.Framework.Common;

namespace Core.CPQ.ProductConfigurator.Domain.Orders.Entities;

public class OrderComment : DomainEntity
{
    private OrderComment()
    {
    }

    private OrderComment(
        Guid id,
        Guid companyId,
        Guid orderId,
        string contentJson,
        Guid authorId,
        string? authorName,
        DateTime createdAt,
        bool isDeleted)
        : base(id)
    {
        CompanyId = companyId;
        OrderId = orderId;
        ContentJson = contentJson;
        AuthorId = authorId;
        AuthorName = authorName;
        CreatedAt = createdAt;
        IsDeleted = isDeleted;
    }

    public Guid CompanyId { get; private set; }

    public Guid OrderId { get; private set; }

    public string ContentJson { get; private set; } = null!;

    public Guid AuthorId { get; private set; }

    public string? AuthorName { get; private set; }

    public DateTime CreatedAt { get; private set; }

    public bool IsDeleted { get; private set; }

    public static OrderComment Create(
        Guid companyId,
        Guid orderId,
        string contentJson,
        Guid authorId,
        string? authorName)
    {
        if (string.IsNullOrWhiteSpace(contentJson))
            throw new ArgumentException("Comment content is empty", nameof(contentJson));

        return new OrderComment(
            Guid.NewGuid(),
            companyId,
            orderId,
            contentJson.Trim(),
            authorId,
            authorName,
            DateTime.UtcNow,
            isDeleted: false);
    }

    public static OrderComment Restore(
        Guid id,
        Guid companyId,
        Guid orderId,
        string contentJson,
        Guid authorId,
        string? authorName,
        DateTime createdAt,
        bool isDeleted)
    {
        return new OrderComment(
            id,
            companyId,
            orderId,
            contentJson,
            authorId,
            authorName,
            createdAt,
            isDeleted);
    }
}
