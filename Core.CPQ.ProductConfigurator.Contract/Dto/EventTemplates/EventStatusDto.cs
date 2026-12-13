namespace Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplates;

public record EventStatusDto
{
    public Guid? Id { get; init; }

    public string Name { get; init; } = null!;

    public string Color { get; init; } = null!;

    public bool IsStarted { get; init; }

    public bool IsFinal { get; init; }

    public List<string> Transitions { get; init; } = [];
}
