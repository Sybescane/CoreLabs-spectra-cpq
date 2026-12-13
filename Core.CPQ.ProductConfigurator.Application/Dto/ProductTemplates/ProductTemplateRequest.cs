using Core.CPQ.ProductConfigurator.Application.Models;

namespace Core.CPQ.ProductConfigurator.Application.Dto.ProductTemplates;

public record class ProductTemplateRequest(
    string CategoryId,
    string CompanyId,
    string Name,
    List<FieldDefinitionDto> Fields);
