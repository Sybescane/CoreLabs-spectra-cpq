namespace Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateFields;

public record UpdateFieldDto(
    string Key,
    string Name,
    string? Description,
    bool IsRequired,
    object? Config);
