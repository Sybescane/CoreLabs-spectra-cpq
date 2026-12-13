using Core.CPQ.ProductConfigurator.Application.Models;
using Core.CPQ.ProductConfigurator.Application.Dto.ProductTemplates;
using Core.CPQ.Framework.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;
using Core.CPQ.ProductConfigurator.Contract.Errors;

namespace Core.CPQ.ProductConfigurator.Application.Services.ProductTemplates;

public interface IProductTemplateService
{
    Task<Guid> CreateTemplateAsync(CompanyContext company, CreateProductTemplateDto dto, CancellationToken cancellationToken = default);
    Task<List<ProductTemplateShortResponse>> GetTemplatesAsync(CompanyContext company, CancellationToken cancellationToken = default);
    Task<GetProductTemplateResult> GetTemplateAsync(CompanyContext company, Guid id, CancellationToken cancellationToken = default);
    Task<List<ProductTemplateResponse>> GetTemplatesAsync(CompanyContext company, Guid[] ids, CancellationToken cancellationToken = default);
    Task DeleteProductTemplateAsync(CompanyContext company, Guid productTemplateId, CancellationToken cancellationToken = default);
    Task RenameProductTemplateAsync(CompanyContext company, Guid templateId, RenameProductTemplateDto dto, CancellationToken cancellationToken = default);
    Task UpdateProductTemplateAsync(CompanyContext company, Guid id, ProductTemplateRequest request, CancellationToken cancellationToken = default);
    Task<AddProductTemplateFieldResult> AddFieldAsync(CompanyContext company, Guid templateId, CreateProductFieldRequest dto, CancellationToken ct);
    Task UpdateFieldAsync(CompanyContext company, Guid templateId, Guid fieldId, UpdateProductFieldRequest dto, CancellationToken ct);
    Task DeleteFieldAsync(CompanyContext company, Guid templateId, Guid fieldId, CancellationToken ct);
}

public union GetProductTemplateResult(
    ProductTemplateResponse,
    ProductTemplateNotFoundError,
    ProductTemplateAccessForbiddenError);

public union AddProductTemplateFieldResult(
    FieldDefinitionDto,
    ProductTemplateNotFoundError,
    ProductTemplateAccessForbiddenError);
