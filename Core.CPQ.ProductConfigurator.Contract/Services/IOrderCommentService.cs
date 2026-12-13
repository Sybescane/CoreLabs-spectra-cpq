using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderComment;

namespace Core.CPQ.ProductConfigurator.Contract.Services;

public interface IOrderCommentService
{
    Task<OrderCommentResponse> CreateAsync(
        RequestContext context,
        Guid orderId,
        CreateOrderCommentRequest request,
        CancellationToken ct = default);

    Task<OrderCommentPageResponse> GetByOrderAsync(
        CompanyContext company,
        Guid orderId,
        DateTime? before,
        int limit,
        CancellationToken ct = default);

    Task DeleteAsync(RequestContext context, Guid orderId, Guid commentId, CancellationToken ct = default);
}
