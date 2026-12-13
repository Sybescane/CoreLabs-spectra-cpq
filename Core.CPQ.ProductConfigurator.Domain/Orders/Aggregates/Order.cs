using Core.CPQ.Framework.Common;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Orders.Entities;

namespace Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;

public class Order : DomainEntity, IFieldValueOwner
{
    private readonly List<OrderVariant> _variants = [];

    private Order()
    {
    }

    private Order(
        Guid id,
        Guid companyId,
        int number,
        Guid templateId,
        Guid currentStatusId,
        AuditInfo auditInfo)
        : base(id)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company id is empty", nameof(companyId));

        if (number <= 0)
            throw new ArgumentException("Order number must be greater than zero", nameof(number));

        if (templateId == Guid.Empty)
            throw new ArgumentException("Template id is empty", nameof(templateId));

        if (currentStatusId == Guid.Empty)
            throw new ArgumentException("Current status id is empty", nameof(currentStatusId));

        CompanyId = companyId;
        Number = number;
        TemplateId = templateId;
        CurrentStatusId = currentStatusId;
        AuditInfo = auditInfo;
    }

    public Guid CompanyId { get; private set; }

    public int Number { get; private set; }

    public Guid TemplateId { get; private set; }

    public Guid CurrentStatusId { get; private set; }

    public OrderStatus? CurrentStatus { get; private set; }

    public AuditInfo AuditInfo { get; private set; } = null!;

    public FieldValueOwnerType FieldValueOwnerType => global::Core.CPQ.ProductConfigurator.Domain.Fields.FieldValueOwnerType.Order;

    public IReadOnlyCollection<OrderVariant> Variants => _variants;

    public static Order Create(
        Guid companyId,
        int number,
        Guid templateId,
        Guid currentStatusId,
        Guid membershipId)
    {
        var order = new Order(
            Guid.NewGuid(),
            companyId,
            number,
            templateId,
            currentStatusId,
            AuditInfo.Create(membershipId));

        order.AddVariant(isPriority: true);

        return order;
    }

    public static Order Restore(
        Guid id,
        Guid companyId,
        int number,
        Guid templateId,
        Guid currentStatusId,
        AuditInfo auditInfo,
        OrderStatus? currentStatus = null,
        IEnumerable<OrderVariant>? variants = null)
    {
        var order = new Order(
            id,
            companyId,
            number,
            templateId,
            currentStatusId,
            auditInfo);

        order.CurrentStatus = currentStatus;

        if (variants is not null)
            order._variants.AddRange(variants);

        return order;
    }

    public OrderVariant AddVariant(bool isPriority = false)
    {
        var variant = OrderVariant.Create(
            CompanyId,
            Id,
            isPriority);

        _variants.Add(variant);

        return variant;
    }

    public void ChangeStatus(
        OrderStatus currentStatus,
        OrderStatus targetStatus,
        Guid membershipId)
    {
        if (currentStatus.Id != CurrentStatusId)
            throw new InvalidOperationException("Текущий статус заказа не совпадает");

        if (!currentStatus.CanTransitionTo(targetStatus.Id))
            throw new InvalidOperationException("Переход запрещён");

        CurrentStatusId = targetStatus.Id;
        CurrentStatus = targetStatus;
        AuditInfo.Touch(membershipId);
    }

    public void SetStatus(Guid statusId, Guid membershipId)
    {
        if (statusId == Guid.Empty)
            throw new ArgumentException("Status id is empty", nameof(statusId));

        CurrentStatusId = statusId;
        AuditInfo.Touch(membershipId);
    }
}
