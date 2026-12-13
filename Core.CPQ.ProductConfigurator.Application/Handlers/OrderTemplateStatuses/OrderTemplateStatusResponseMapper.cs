using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateEmbeddedStatus;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplateStatuses;

internal static class OrderTemplateStatusResponseMapper
{
    public static StatusResponse ToResponse(OrderStatus status) => new()
    {
        Id = status.Id,
        TemplateId = status.OrderTemplateId,
        Name = status.Name,
        Color = status.Color,
        IsStarted = status.IsStarted,
        IsFinal = status.IsFinal,
        Transitions = status.AllowedTransitionIds.Select(x => x.ToString()).ToList()
    };
}
