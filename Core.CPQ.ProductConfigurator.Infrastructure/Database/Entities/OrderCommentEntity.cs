using Core.CPQ.Framework.Persistence;

namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class OrderCommentEntity : CompanyEntity
{
    public required Guid OrderId { get; set; }
    public OrderEntity Order { get; set; } = null!;
    public required string ContentJson { get; set; }
    public Guid AuthorId { get; set; }
    public string? AuthorName { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public bool IsDeleted { get; set; }
}
