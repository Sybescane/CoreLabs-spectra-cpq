using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;
using Core.CPQ.ProductConfigurator.Domain.Products;

namespace Core.CPQ.ProductConfigurator.Application.Security;

internal static class OwnershipGuard
{
    public static void EnsureCompany(Guid resourceCompanyId, Guid companyId)
    {
        if (resourceCompanyId != companyId)
            throw new ForbiddenAccessException("Нет доступа");
    }

    public static void EnsureVariantBelongsToOrder(
        OrderVariant variant,
        Guid orderId)
    {
        if (variant.OrderId != orderId)
            throw new NotFoundException<OrderVariant>(variant.Id);
    }

    public static void EnsureProductBelongsToOrderVariant(
        Product product,
        Guid orderId,
        Guid variantId)
    {
        if (product.OrderId != orderId || product.VariantId != variantId)
            throw new NotFoundException<Product>(product.Id);
    }

    public static void EnsureCommentBelongsToOrder(
        OrderComment comment,
        Guid orderId)
    {
        if (comment.OrderId != orderId)
            throw new NotFoundException<OrderComment>(comment.Id);
    }
}
