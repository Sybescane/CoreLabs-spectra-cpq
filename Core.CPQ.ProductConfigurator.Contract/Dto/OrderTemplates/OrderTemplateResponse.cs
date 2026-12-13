using Core.CPQ.ProductConfigurator.Contract.Models;

namespace Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplates;

public record OrderFormResponse
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public required List<FieldDefinitionDto> Fields { get; init; } = [];
}

public record OrderTemplateResponse
{
    public required Guid Id { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public bool IsDefault { get; init; }
    public DateTime Updated { get; init; }
    public List<OrderFormResponse> Forms { get; init; } = [];
}
