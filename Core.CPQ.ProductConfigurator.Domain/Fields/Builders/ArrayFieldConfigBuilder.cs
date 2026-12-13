namespace Core.CPQ.ProductConfigurator.Domain.Fields.Builders;

// public class ArrayFieldConfigBuilder : FieldConfigBuilderBase
// {
//     private readonly ArrayFieldConfig _config = new();
//     
//     public override FieldConfig Build() => _config;
//     
//     public ArrayFieldConfigBuilder WithElementType(FieldType fieldType)
//     {
//         _config.ElementType = fieldType;
//         return this;
//     }
//
//     public ArrayFieldConfigBuilder WithElementConfig(FieldConfig fieldConfig)
//     {
//         _config.ElementConfig = fieldConfig;
//         return this;
//     }
//
//     public ArrayFieldConfigBuilder WithMinItems(int minItems)
//     {
//         _config.MinItems = minItems;
//         return this;
//     }
//
//     public ArrayFieldConfigBuilder WithMaxItems(int maxItems)
//     {
//         _config.MaxItems = maxItems;
//         return this;
//     }
//
//     public ArrayFieldConfigBuilder WithUniqueItems(bool uniqueItems)
//     {
//         _config.UniqueItems = uniqueItems;
//         return this;
//     }
// }