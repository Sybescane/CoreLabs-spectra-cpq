namespace Core.CPQ.ProductConfigurator.Contract.Dto.Orders;

public record UpdateOrderStatusRequest
{
    public required Guid TargetStatusId { get; init; }
};