namespace Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

// public class ObjectFieldConfig : FieldConfig
// {
//     public override FieldType Type => FieldType.Object;
//     public List<FieldDefinition> Fields { get; set; } = [];
//     
//     public override BsonValue GetDefaultValue()
//     {
//         // Возвращаем пустой объект (BsonDocument) по умолчанию
//         var document = new BsonDocument();
//         foreach (var field in Fields)
//         {
//             document[field.Name] = field.FieldConfig.GetDefaultValue();
//         }
//         return document;
//     }
// }