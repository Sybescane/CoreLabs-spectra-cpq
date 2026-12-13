using Core.CPQ.ProductConfigurator.Contract.Models;

namespace Core.CPQ.ProductConfigurator.Contract.Dto.EventTemplates;

public record CreateEventTemplateDto(
    string Name,
    string? Description,
    IReadOnlyCollection<EventStatusDto> Statuses,
    IReadOnlyCollection<FieldDefinitionDto> Fields);
