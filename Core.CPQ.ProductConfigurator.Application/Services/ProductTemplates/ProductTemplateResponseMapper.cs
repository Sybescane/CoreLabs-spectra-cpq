using Core.CPQ.ProductConfigurator.Application.Models;
using Core.CPQ.ProductConfigurator.Application.Dto.ProductTemplates;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Application.Services.ProductTemplates.DependencyRules;

namespace Core.CPQ.ProductConfigurator.Application.Services.ProductTemplates;

internal static class ProductTemplateResponseMapper
{
    public static ProductTemplateResponse ToResponse(ProductTemplate template)
    {
        return new ProductTemplateResponse
        {
            Id = template.Id,
            CategoryId = template.CategoryId,
            Name = template.Name,
            CompanyId = template.CompanyId,
            Pricing = new ProductPricingDto
            {
                PricingMode = template.Pricing.PricingMode,
                BasePrice = template.Pricing.BasePrice,
                UnitPriceFormula = template.Pricing.UnitPriceFormula,
                UnitOptions = template.Pricing.UnitOptions
                    .Select(o => new ProductUnitOptionDto
                    {
                        UnitsPerPack = o.UnitsPerPack,
                        PackPrice = o.PackPrice
                    })
                    .ToList()
            },
            Fields = template.Fields
                .Select(f => ToApplication(template.CompanyId, f))
                .ToList(),
            DependencyRules = ProductDependencyRuleMapper.ToResponseList(template.DependencyRules)
        };
    }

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
