using Core.CPQ.ProductConfigurator.Contract.Models;

namespace Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplates;

public record EventTemplateDto(
    string Id,
    string CompanyId,
    string Name,
    string? Description,
    List<EventStatusDto> Statuses,
    List<FieldDefinitionDto> Fields);
