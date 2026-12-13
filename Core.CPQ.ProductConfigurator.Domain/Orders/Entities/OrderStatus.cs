using Core.CPQ.Framework.Common;

namespace Core.CPQ.ProductConfigurator.Domain.Orders.Entities;

public class OrderStatus : DomainEntity
{
    public const string DraftColor = OrderStatusColors.Gray;
    public const string CompletedColor = OrderStatusColors.Green;

    private readonly List<OrderStatus> _allowedTransitions = [];

    private OrderStatus()
    {
    }

    private OrderStatus(
        Guid id,
        Guid templateId,
        Guid companyId,
        string name,
        string color,
        bool isStarted,
        bool isFinal)
        : base(id)
    {
        OrderTemplateId = templateId;
        CompanyId = companyId;
        Name = name;
        Color = ValidateColor(color);
        IsStarted = isStarted;
        IsFinal = isFinal;
    }

    public Guid CompanyId { get; private set; }

    public Guid OrderTemplateId { get; private set; }

    public string Name { get; private set; } = null!;

    public string Color { get; private set; } = null!;

    public bool IsStarted { get; private set; }

    public bool IsFinal { get; private set; }

    public IReadOnlyCollection<OrderStatus> AllowedTransitions
        => _allowedTransitions;

    public static OrderStatus Create(
        Guid templateId,
        Guid companyId,
        string name,
        string color,
        bool isStarted = false,
        bool isFinal = false)
    {
        return new OrderStatus(
            Guid.NewGuid(),
            templateId,
            companyId,
            name,
            color,
            isStarted,
            isFinal);
    }

    public static OrderStatus Restore(
        Guid id,
        Guid templateId,
        Guid companyId,
        string name,
        string color,
        bool isStarted,
        bool isFinal)
    {
        return new OrderStatus(
            id,
            templateId,
            companyId,
            name,
            color,
            isStarted,
            isFinal);
    }

    public static OrderStatus CreateDraft(
        Guid templateId,
        Guid companyId)
    {
        return Create(
            templateId,
            companyId,
            "Черновик",
            DraftColor,
            isStarted: true);
    }

    public static OrderStatus CreateCompleted(
        Guid templateId,
        Guid companyId)
    {
        return Create(
            templateId,
            companyId,
            "Завершён",
            CompletedColor,
            isFinal: true);
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Название статуса пустое");

        Name = name.Trim();
    }

    public void ChangeColor(string color)
    {
        Color = ValidateColor(color);
    }

    public void ChangeFlags(
        bool isStarted,
        bool isFinal)
    {
        IsStarted = isStarted;
        IsFinal = isFinal;
    }

    public void Update(
        string name,
        string color,
        bool isStarted,
        bool isFinal)
    {
        Rename(name);
        ChangeColor(color);
        ChangeFlags(isStarted, isFinal);
    }

    public void AllowTransitionTo(OrderStatus target)
    {
        if (target.Id == Id)
            throw new InvalidOperationException(
                "Нельзя сделать переход в самого себя");

        if (_allowedTransitions.Any(x => x.Id == target.Id))
            return;

        _allowedTransitions.Add(target);
    }

    public void RemoveTransitionTo(Guid targetStatusId)
    {
        var target = _allowedTransitions
            .FirstOrDefault(x => x.Id == targetStatusId);

        if (target is null)
            return;

        _allowedTransitions.Remove(target);
    }

    public bool CanTransitionTo(Guid targetStatusId)
    {
        return _allowedTransitions.Any(x => x.Id == targetStatusId);
    }

    public IReadOnlyCollection<Guid> AllowedTransitionIds
        => _allowedTransitions.Select(x => x.Id).ToList();

    private static string ValidateColor(string color)
    {
        if (string.IsNullOrWhiteSpace(color))
            throw new InvalidOperationException("Цвет статуса пустой");

        var normalizedColor = color.Trim();

        if (!OrderStatusColors.Contains(normalizedColor))
            throw new InvalidOperationException($"Недопустимый цвет статуса '{normalizedColor}'");

        return normalizedColor;
    }
}
