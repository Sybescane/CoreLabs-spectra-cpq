using Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplates;
using Core.CPQ.ProductConfigurator.Contract.Models;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Orders.Aggregates;

namespace Core.CPQ.ProductConfigurator.Application.Handlers.OrderTemplates;

internal static class OrderTemplateResponseMapper
{
    public static OrderTemplateResponse ToResponse(OrderTemplate template)
    {
        var forms = template.Forms
            .OrderBy(f => f.Order)
            .Select(f => new OrderFormResponse
            {
                Id = f.Id,
                Name = f.Name,
                Fields = f.Fields
                    .OrderBy(ff => ff.Order)
                    .Select(ff => MapField(template.CompanyId, ff))
                    .ToList()
            })
            .ToList();

        return new OrderTemplateResponse
        {
            Id = template.Id,
            Name = template.Name,
            Description = template.Description,
            IsDefault = template.IsDefault,
            Updated = template.AuditInfo.UpdatedAt,
            Forms = forms
        };
    }

    private static FieldDefinitionDto MapField(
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
            LogicalType = MapLogicalType(field.Type),
            StorageType = MapStorageType(field.Config),
            Config = field.Config
        };
    }

    private static FieldLogicalTypeDto MapLogicalType(FieldType type)
    {
        return type switch
        {
            FieldType.Text => FieldLogicalTypeDto.Text,
            FieldType.Number => FieldLogicalTypeDto.Number,
            FieldType.Switch => FieldLogicalTypeDto.Switch,
            FieldType.Select => FieldLogicalTypeDto.Select,
            FieldType.Date => FieldLogicalTypeDto.Date,
            FieldType.User => FieldLogicalTypeDto.User,
            _ => throw new ArgumentOutOfRangeException(nameof(type), type, null)
        };
    }

    private static FieldStorageTypeDto MapStorageType(FieldConfig config)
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
