using Core.CPQ.ProductConfigurator.Application.Models;

namespace Core.CPQ.ProductConfigurator.Application.Dto.OrderTemplates;

public record UpdateOrderTemplateDto(
    Guid Id,
    string Name,
    string Description,
    List<OrderFormDto> Forms);

public record OrderFormDto
{
    public required string Name { get; set; }
    public required List<FieldDefinitionDto> Fields { get; set; } = [];
}
