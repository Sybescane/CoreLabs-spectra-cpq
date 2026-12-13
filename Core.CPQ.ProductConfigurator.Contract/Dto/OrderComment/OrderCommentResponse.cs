namespace Core.CPQ.ProductConfigurator.Contract.Dto.OrderComment;

public class OrderCommentResponse
{
    public string Id { get; set; } = null!;
    public string ContentJson { get; set; } = null!;
    public bool IsDeleted { get; set; }

    public Guid AuthorId { get; set; }
    public string? AuthorName { get; set; }
    public DateTime CreatedAt { get; set; }
}
