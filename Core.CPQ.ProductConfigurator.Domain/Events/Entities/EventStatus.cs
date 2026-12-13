using Core.CPQ.Framework.Common;

namespace Core.CPQ.ProductConfigurator.Domain.Events.Entities;

public class EventStatus : DomainEntity
{
    public const string DraftColor = "bg-gray-500 text-white";
    public const string CompletedColor = "bg-green-500 text-white";

    private readonly HashSet<Guid> _allowedTransitionIds = [];

    private EventStatus()
    {
    }

    private EventStatus(
        Guid id,
        Guid eventTemplateId,
        Guid companyId,
        string name,
        string color,
        bool isStarted,
        bool isFinal)
        : base(id)
    {
        if (eventTemplateId == Guid.Empty)
            throw new ArgumentException("Event template id is empty", nameof(eventTemplateId));

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company id is empty", nameof(companyId));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Status name is empty", nameof(name));

        if (string.IsNullOrWhiteSpace(color))
            throw new ArgumentException("Status color is empty", nameof(color));

        EventTemplateId = eventTemplateId;
        CompanyId = companyId;
        Name = name.Trim();
        Color = color.Trim();
        IsStarted = isStarted;
        IsFinal = isFinal;
    }

    public Guid CompanyId { get; private set; }

    public Guid EventTemplateId { get; private set; }

    public string Name { get; private set; } = null!;

    public string Color { get; private set; } = null!;

    public bool IsStarted { get; private set; }

    public bool IsFinal { get; private set; }

    public IReadOnlyCollection<Guid> AllowedTransitionIds => _allowedTransitionIds;

    public static EventStatus Create(
        Guid eventTemplateId,
        Guid companyId,
        string name,
        string color,
        bool isStarted = false,
        bool isFinal = false)
    {
        return new EventStatus(
            Guid.NewGuid(),
            eventTemplateId,
            companyId,
            name,
            color,
            isStarted,
            isFinal);
    }

    public static EventStatus Restore(
        Guid id,
        Guid eventTemplateId,
        Guid companyId,
        string name,
        string color,
        bool isStarted,
        bool isFinal)
    {
        return new EventStatus(
            id,
            eventTemplateId,
            companyId,
            name,
            color,
            isStarted,
            isFinal);
    }

    public static EventStatus CreateDraft(Guid eventTemplateId, Guid companyId)
    {
        return Create(
            eventTemplateId,
            companyId,
            "Черновик",
            DraftColor,
            isStarted: true);
    }

    public static EventStatus CreateCompleted(Guid eventTemplateId, Guid companyId)
    {
        return Create(
            eventTemplateId,
            companyId,
            "Завершён",
            CompletedColor,
            isFinal: true);
    }

    public void Update(
        string name,
        string color,
        bool isStarted,
        bool isFinal)
    {
        Rename(name);
        ChangeColor(color);
        IsStarted = isStarted;
        IsFinal = isFinal;
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new InvalidOperationException("Название статуса пустое");

        Name = name.Trim();
    }

    public void ChangeColor(string color)
    {
        if (string.IsNullOrWhiteSpace(color))
            throw new InvalidOperationException("Цвет статуса пустой");

        Color = color.Trim();
    }

    public bool AllowTransitionTo(Guid targetStatusId)
    {
        if (targetStatusId == Guid.Empty)
            throw new ArgumentException("Target status id is empty", nameof(targetStatusId));

        if (targetStatusId == Id)
            throw new InvalidOperationException("Нельзя сделать переход в самого себя");

        return _allowedTransitionIds.Add(targetStatusId);
    }

    public void RemoveTransitionTo(Guid targetStatusId)
    {
        _allowedTransitionIds.Remove(targetStatusId);
    }

    public bool CanTransitionTo(Guid targetStatusId)
    {
        return _allowedTransitionIds.Contains(targetStatusId);
    }
}
