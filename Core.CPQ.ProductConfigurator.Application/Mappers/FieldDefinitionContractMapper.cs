using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using ContractFieldDefinitionDto = Core.CPQ.ProductConfigurator.Contract.Models.FieldDefinitionDto;
using ContractFieldLogicalTypeDto = Core.CPQ.ProductConfigurator.Contract.Models.FieldLogicalTypeDto;
using ContractFieldStorageTypeDto = Core.CPQ.ProductConfigurator.Contract.Models.FieldStorageTypeDto;

namespace Core.CPQ.ProductConfigurator.Application.Mappers;

internal static class FieldDefinitionContractMapper
{
    public static ContractFieldDefinitionDto ToContract(this FieldDefinition field, Guid companyId)
    {
        return new ContractFieldDefinitionDto
        {
            Id = field.Id,
            CompanyId = companyId,
            Key = field.Key,
            Name = field.Name,
            Description = field.Description,
            IsRequired = field.IsRequired,
            LogicalType = ToContractLogicalType(field.Type),
            StorageType = ToContractStorageType(field.Config),
            Config = field.Config
        };
    }

    private static ContractFieldLogicalTypeDto ToContractLogicalType(FieldType type)
    {
        return type switch
        {
            FieldType.Text => ContractFieldLogicalTypeDto.Text,
            FieldType.Number => ContractFieldLogicalTypeDto.Number,
            FieldType.Switch => ContractFieldLogicalTypeDto.Switch,
            FieldType.Select => ContractFieldLogicalTypeDto.Select,
            FieldType.Date => ContractFieldLogicalTypeDto.Date,
            FieldType.User => ContractFieldLogicalTypeDto.User,
            _ => throw new InvalidOperationException($"Unknown field logical type: {type}")
        };
    }

    private static ContractFieldStorageTypeDto ToContractStorageType(FieldConfig config)
    {
        return config switch
        {
            NumberFieldConfig => ContractFieldStorageTypeDto.Number,
            SwitchFieldConfig => ContractFieldStorageTypeDto.Boolean,
            DateTimeFieldConfig => ContractFieldStorageTypeDto.Date,
            _ => ContractFieldStorageTypeDto.Text
        };
    }
}
