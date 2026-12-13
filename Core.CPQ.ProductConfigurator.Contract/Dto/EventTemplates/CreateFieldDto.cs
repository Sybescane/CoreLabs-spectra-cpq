namespace Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplates;

public record CreateFieldDto
{
    public required string Type { get; init; }
}
