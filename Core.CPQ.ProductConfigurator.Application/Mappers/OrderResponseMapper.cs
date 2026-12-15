using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;

namespace Core.CPQ.ProductConfigurator.Application.Mappers;

internal static class OrderResponseMapper
{
    public static OrderInfoResponse ToResponse(
        Order order,
        OrderTemplate template,
        IReadOnlyCollection<FieldValue> fields)
    {
        var fieldDict = fields.ToDictionary(x => x.FieldId);

        var forms = template.Forms
            .OrderBy(f => f.Order)
            .Select(form => new OrderFormDataResponse
            {
                FormId = form.Id,
                FormName = form.Name,
                Fields = form.Fields.Select(field =>
                {
                    fieldDict.TryGetValue(field.Id, out var fieldValue);

                    return new FieldDataResponse
                    {
                        FieldId = field.Id,
                        Value = fieldValue?.GetValue()
                    };
                }).ToList()
            })
            .ToList();

        var currentStatus = order.CurrentStatus
            ?? throw new InvalidOperationException($"Order {order.Id} has no current status loaded");

        return new OrderInfoResponse
        {
            Id = order.Id,
            Number = order.Number,
            TemplateId = order.TemplateId,
            TemplateName = template.Name,
            OrderData = forms,
            Status = new OrderStatusResponse
            {
                Id = currentStatus.Id,
                Name = currentStatus.Name,
                Color = currentStatus.Color,
                IsStarted = currentStatus.IsStarted,
                IsFinal = currentStatus.IsFinal,
                Transitions = currentStatus.AllowedTransitionIds.ToList()
            },
            Created = order.AuditInfo.CreatedAt,
            Updated = order.AuditInfo.UpdatedAt
        };
    }
}
