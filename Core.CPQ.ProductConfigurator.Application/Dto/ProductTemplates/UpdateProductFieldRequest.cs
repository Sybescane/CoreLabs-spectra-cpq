using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Application.Dto.ProductTemplates;

public class UpdateProductFieldRequest
{
    public required string Key { get; init; }
    public required string Name { get; init; }
    public string? Description { get; init; }
    public bool IsRequired { get; init; }
    public required FieldConfig Config { get; init; }
}
