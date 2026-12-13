using System.Text.Json;
using Core.CPQ.ProductConfigurator.Application.Configurator.Converters;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Application.Models;
using Core.CPQ.ProductConfigurator.Contract.Models.Enums;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using ContractFieldDefinitionDto = Core.CPQ.ProductConfigurator.Contract.Models.FieldDefinitionDto;
using ContractFieldLogicalTypeDto = Core.CPQ.ProductConfigurator.Contract.Models.FieldLogicalTypeDto;
using ContractFieldStorageTypeDto = Core.CPQ.ProductConfigurator.Contract.Models.FieldStorageTypeDto;

namespace Core.CPQ.ProductConfigurator.Application.Mappers;

internal static class FieldDefinitionApplicationMapper
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        PropertyNameCaseInsensitive = true,
        Converters =
        {
            new FieldConfigConverter()
        }
    };

    public static FieldDefinitionDto ToApplication(this ContractFieldDefinitionDto field)
    {
        return new FieldDefinitionDto
        {
            Id = field.Id,
            CompanyId = field.CompanyId,
            Key = field.Key,
            Name = field.Name,
            Description = field.Description,
            IsRequired = field.IsRequired,
            Type = ToDomainLogicalType(field.LogicalType),
            StorageType = ToApplicationStorageType(field.StorageType),
            Config = field.Config.ToDomainConfig()
        };
    }

    public static List<FieldDefinitionDto> ToApplication(
        this IEnumerable<ContractFieldDefinitionDto> fields)
    {
        return fields.Select(ToApplication).ToList();
    }

    public static FieldConfig ToDomainConfig(this object? config)
    {
        if (config is null)
            throw new InvalidOperationException("Field config is required");

        if (config is FieldConfig domainConfig)
            return domainConfig;

        if (config is JsonElement jsonElement)
        {
            return jsonElement.Deserialize<FieldConfig>(JsonOptions)
                   ?? throw new InvalidOperationException("Cannot deserialize field config");
        }

        var json = JsonSerializer.Serialize(config, JsonOptions);

        return JsonSerializer.Deserialize<FieldConfig>(json, JsonOptions)
               ?? throw new InvalidOperationException(
                   $"Cannot deserialize field config. Actual type: {config.GetType().FullName}");
    }

    public static FieldConfig ToDomain(this FieldConfig config)
    {
        return config;
    }

    public static FieldType ToDomainFieldType(this FieldLogicalType type)
    {
        return type switch
        {
            FieldLogicalType.Text => FieldType.Text,
            FieldLogicalType.Number => FieldType.Number,
            FieldLogicalType.Switch => FieldType.Switch,
            FieldLogicalType.Select => FieldType.Select,
            FieldLogicalType.Date => FieldType.Date,
            FieldLogicalType.User => FieldType.User,
            _ => throw new InvalidOperationException($"Unknown field logical type: {type}")
        };
    }

    private static FieldType ToDomainLogicalType(ContractFieldLogicalTypeDto type)
    {
        return type switch
        {
            ContractFieldLogicalTypeDto.Text => FieldType.Text,
            ContractFieldLogicalTypeDto.Number => FieldType.Number,
            ContractFieldLogicalTypeDto.Switch => FieldType.Switch,
            ContractFieldLogicalTypeDto.Select => FieldType.Select,
            ContractFieldLogicalTypeDto.Date => FieldType.Date,
            ContractFieldLogicalTypeDto.User => FieldType.User,
            _ => throw new InvalidOperationException($"Unknown field logical type: {type}")
        };
    }

    private static FieldStorageTypeDto ToApplicationStorageType(ContractFieldStorageTypeDto type)
    {
        return type switch
        {
            ContractFieldStorageTypeDto.Text => FieldStorageTypeDto.Text,
            ContractFieldStorageTypeDto.Number => FieldStorageTypeDto.Number,
            ContractFieldStorageTypeDto.Boolean => FieldStorageTypeDto.Boolean,
            ContractFieldStorageTypeDto.Date => FieldStorageTypeDto.Date,
            ContractFieldStorageTypeDto.Jsonb => FieldStorageTypeDto.Jsonb,
            _ => throw new InvalidOperationException($"Unknown field storage type: {type}")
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
