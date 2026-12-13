using System.ComponentModel.DataAnnotations;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Context;
using Core.CPQ.Framework.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Application.Security;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderComment;
using Core.CPQ.ProductConfigurator.Contract.Services;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;

namespace Core.CPQ.ProductConfigurator.Application.Services.OrderComment;

internal class OrderCommentService(
    IOrderCommentRepository orderCommentRepository,
    IOrderRepository orderRepository,
    IProductConfiguratorUnitOfWork unitOfWork)
    : IOrderCommentService
{
    public async Task<OrderCommentResponse> CreateAsync(
        RequestContext context,
        Guid orderId,
        CreateOrderCommentRequest request,
        CancellationToken ct = default)
    {
        var membershipId = context.MembershipId;
        var text = request.ContentJson.Trim();
        if (string.IsNullOrWhiteSpace(text))
            throw new ValidationException("Комментарий не может быть пустым.");

        var order = await GetOrderForCompanyAsync(context.Company, orderId, ct);

        var entity = Domain.Orders.Entities.OrderComment.Create(
            context.CompanyId,
            order.Id,
            text,
            membershipId,
            context.Actor.DisplayName);

        await orderCommentRepository.AddAsync(entity, ct);
        await unitOfWork.SaveChangesAsync(ct);

        return ToDto(entity);
    }

    public async Task<OrderCommentPageResponse> GetByOrderAsync(
        CompanyContext company,
        Guid orderId,
        DateTime? before,
        int limit,
        CancellationToken ct = default)
    {
        var order = await GetOrderForCompanyAsync(company, orderId, ct);

        var docs = await orderCommentRepository.GetByCursorAsync(order.Id, before, limit, ct);

        var items = docs.Select(ToDto).ToList();

        DateTime? nextCursor = items.Count != 0
            ? items.Last().CreatedAt
            : null;

        return new OrderCommentPageResponse
        {
            Items = items,
            NextCursor = nextCursor
        };
    }

    public async Task DeleteAsync(RequestContext context, Guid orderId, Guid commentId, CancellationToken ct = default)
    {
        var order = await GetOrderForCompanyAsync(context.Company, orderId, ct);

        var comment = await orderCommentRepository.GetByIdAsync(commentId, ct);
        if (comment is null)
            throw new NotFoundException($"Comment '{commentId}' not found");

        OwnershipGuard.EnsureCompany(comment.CompanyId, context.CompanyId);
        OwnershipGuard.EnsureCommentBelongsToOrder(comment, order.Id);

        if (!Equals(comment.AuthorId, context.MembershipId))
            throw new ForbiddenAccessException("Удалять комментарий может только автор.");

        orderCommentRepository.Delete(comment);
        await unitOfWork.SaveChangesAsync(ct);
    }

    private async Task<Order> GetOrderForCompanyAsync(
        CompanyContext company,
        Guid orderId,
        CancellationToken ct)
    {
        var order = await orderRepository.GetByIdAsync(orderId, ct)
                    ?? throw new NotFoundException<Order>(orderId);

        OwnershipGuard.EnsureCompany(order.CompanyId, company.CompanyId);

        return order;
    }

    private static OrderCommentResponse ToDto(Domain.Orders.Entities.OrderComment e) => new()
    {
        Id = e.Id.ToString(),
        ContentJson = e.ContentJson,
        AuthorId = e.AuthorId,
        AuthorName = e.AuthorName,
        CreatedAt = e.CreatedAt,
        IsDeleted = e.IsDeleted,
    };
}
