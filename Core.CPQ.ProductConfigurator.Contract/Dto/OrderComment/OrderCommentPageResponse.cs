namespace Core.CPQ.ProductConfigurator.Contract.Dto.OrderComment;

public class OrderCommentPageResponse
{
    public List<OrderCommentResponse> Items { get; set; } = new();
    public DateTime? NextCursor { get; set; }
}
