using System.ComponentModel.DataAnnotations;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Context;
using Core.CPQ.Framework.Persistence;
using Core.CPQ.ProductConfigurator.Application.Persistence;
using Core.CPQ.ProductConfigurator.Application.Mappers;
using Core.CPQ.ProductConfigurator.Application.Models;
using Core.CPQ.ProductConfigurator.Application.Configurator;
using Core.CPQ.ProductConfigurator.Application.Dto.ProductTemplates;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;
using Core.CPQ.ProductConfigurator.Contract.Errors;
using Core.CPQ.ProductConfigurator.Contract.Models.Enums;
using Core.CPQ.ProductConfigurator.Contract.Services.ProductTemplates;
using Core.CPQ.ProductConfigurator.Application.Persistence.Repositories;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Application.Services.ProductTemplates.DependencyRules;

namespace Core.CPQ.ProductConfigurator.Application.Services.ProductTemplates;

internal class ProductTemplateService(
    IProductTemplateRepository templateRepo,
    IProductCategoryRepository categoryRepo,
    IFieldValueRepository fieldValueRepo,
    IProductConfiguratorUnitOfWork uow,
    FieldSchemaValidator fieldSchemaValidator)
    : IProductTemplateService
{
    public async Task<Guid> CreateTemplateAsync(
        CompanyContext company,
        CreateProductTemplateDto dto,
        CancellationToken ct = default)
    {
        var companyId = company.CompanyId;

        var names = await templateRepo.GetNamesByPrefix(
            companyId,
            dto.CategoryId,
            "Новый продукт",
            ct);

        var domainTemplate = ProductTemplate.Create(
            companyId,
            dto.CategoryId,
            names);

        await templateRepo.AddAsync(domainTemplate, ct);

        try
        {
            await uow.SaveChangesAsync(ct);
        }
        catch (UniqueConstraintViolationException)
        {
            throw new ValidationException("Продукт с таким именем уже существует");
        }

        return domainTemplate.Id;
    }

    // ───────────────── GET ─────────────────

    public async Task<GetProductTemplateResult> GetTemplateAsync(CompanyContext company, Guid id, CancellationToken ct)
    {
        var template = await templateRepo.GetFull(id, ct);

        if (template is null)
            return new ProductTemplateNotFoundError(id);

        if (template.CompanyId != company.CompanyId)
            return new ProductTemplateAccessForbiddenError(id);

        return ProductTemplateResponseMapper.ToResponse(template);
    }

    public async Task<List<ProductTemplateShortResponse>> GetTemplatesAsync(CompanyContext company, CancellationToken ct)
    {
        var templates = await templateRepo.GetAllAsync(ct);
        templates = templates.Where(x => x.CompanyId == company.CompanyId).ToList();

        var categoryIds = templates.Select(x => x.CategoryId).Distinct().ToList();
        var categories = await categoryRepo.FindAsync(x => categoryIds.Contains(x.Id), ct);

        return templates.Select(t => new ProductTemplateShortResponse
        {
            Id = t.Id,
            Name = t.Name,
            CategoryId = t.CategoryId,
            CategoryName = categories.FirstOrDefault(x => x.Id == t.CategoryId)?.Name ?? "Без категории"
        }).ToList();
    }
    
    public async Task<List<ProductTemplateResponse>> GetTemplatesAsync(
        CompanyContext company,
        Guid[] ids,
        CancellationToken ct = default)
    {
        var templates = await templateRepo.GetByIdsAsync(ids, ct);
        templates = templates.Where(x => x.CompanyId == company.CompanyId).ToList();

        return templates.Select(ProductTemplateResponseMapper.ToResponse).ToList();
    }

    // ───────────────── DELETE ─────────────────

    public async Task DeleteProductTemplateAsync(CompanyContext company, Guid id, CancellationToken ct)
    {
        var template = await templateRepo.GetByIdAsync(id, ct)
            ?? throw new NotFoundException("Product template not found");

        if (template.CompanyId != company.CompanyId)
            throw new ForbiddenAccessException();

        await templateRepo.DeleteAsync(id, ct);
    }

    // ───────────────── RENAME ─────────────────

    public async Task RenameProductTemplateAsync(CompanyContext company, Guid id, RenameProductTemplateDto dto, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            throw new ValidationException("Название не может быть пустым");

        var template = await templateRepo.GetDomainByIdAsync(id, ct)
            ?? throw new NotFoundException();

        if (template.CompanyId != company.CompanyId)
            throw new ForbiddenAccessException();

        template.Rename(dto.Name);
        await templateRepo.UpdateAsync(template, ct);

        try
        {
            await uow.SaveChangesAsync(ct);
        }
        catch (UniqueConstraintViolationException)
        {
            throw new ValidationException("Продукт с таким именем уже существует");
        }
    }

    // ───────────────── UPDATE ─────────────────

    public async Task UpdateProductTemplateAsync(CompanyContext company, Guid id, ProductTemplateRequest dto, CancellationToken ct)
    {
        var template = await templateRepo.GetDomainByIdAsync(id, ct)
            ?? throw new NotFoundException();

        if (template.CompanyId != company.CompanyId)
            throw new ForbiddenAccessException();

        template.Rename(dto.Name);
        await templateRepo.UpdateAsync(template, ct);

        try
        {
            await uow.SaveChangesAsync(ct);
        }
        catch (UniqueConstraintViolationException)
        {
            throw new ValidationException("Template already exists");
        }
    }

    // ───────────────── FIELDS ─────────────────

    public async Task<AddProductTemplateFieldResult> AddFieldAsync(
        CompanyContext company,
        Guid templateId,
        CreateProductFieldRequest dto,
        CancellationToken ct)
    {
        var template = await templateRepo.GetFull(templateId, ct);

        if (template is null)
            return new ProductTemplateNotFoundError(templateId);

        if (template.CompanyId != company.CompanyId)
            return new ProductTemplateAccessForbiddenError(templateId);

        var productField = template.AddDefaultField(
            dto.LogicalType.ToDomainFieldType(),
            fieldSchemaValidator);

        await templateRepo.AddFieldAsync(template.Id, productField, ct);

        await uow.SaveChangesAsync(ct);

        return ToApplication(template.CompanyId, productField);
    }

    public async Task UpdateFieldAsync(CompanyContext company, Guid templateId, Guid fieldId, UpdateProductFieldRequest dto, CancellationToken ct)
    {
        var template = await templateRepo.GetFull(templateId, ct)
                       ?? throw new NotFoundException("Product template not found");

        if (template.CompanyId != company.CompanyId)
            throw new ForbiddenAccessException();

        var productField = template.UpdateField(
            fieldId,
            dto.Key,
            dto.Name,
            dto.Description,
            dto.IsRequired,
            dto.Config.ToDomain(),
            fieldSchemaValidator);

        templateRepo.UpdateField(template.Id, productField);

        await uow.SaveChangesAsync(ct);
    }

    public async Task DeleteFieldAsync(CompanyContext company, Guid templateId, Guid fieldId, CancellationToken ct)
    {
        var template = await templateRepo.GetFull(templateId, ct)
                       ?? throw new NotFoundException("Product template not found");

        if (template.CompanyId != company.CompanyId)
            throw new ForbiddenAccessException();

        var productField = template.RemoveField(fieldId);

        await fieldValueRepo.DeleteByOwnerField(
            FieldValueOwnerType.Product,
            productField.Id,
            template.CompanyId,
            ct);

        await templateRepo.DeleteFieldAsync(
            template.Id,
            productField.Id,
            ct);
        await uow.SaveChangesAsync(ct);
    }

    // ───────────────── HELPERS ─────────────────

    private static FieldDefinitionDto ToApplication(
        Guid companyId,
        FieldDefinition field)
    {
        return new FieldDefinitionDto
        {
            Id = field.Id,
            CompanyId = companyId,
            Key = field.Key,
            Name = field.Name,
            Description = field.Description,
            IsRequired = field.IsRequired,
            Type = field.Type,
            StorageType = ToApplicationStorageType(field.Config),
            Config = field.Config
        };
    }

    private static FieldStorageTypeDto ToApplicationStorageType(FieldConfig config)
    {
        return config switch
        {
            NumberFieldConfig => FieldStorageTypeDto.Number,
            SwitchFieldConfig => FieldStorageTypeDto.Boolean,
            DateTimeFieldConfig => FieldStorageTypeDto.Date,
            _ => FieldStorageTypeDto.Text
        };
    }

}
