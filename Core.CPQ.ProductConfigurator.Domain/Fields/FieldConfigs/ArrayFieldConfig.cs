namespace Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

/// <summary>
/// Конфиг для поля-массива. Используется с типом <see cref="FieldType.Array"/>.
/// </summary>
// public class ArrayFieldConfig : FieldConfig
// {
//     public override FieldType Type => FieldType.Array;
//     /// <summary>
//     /// Тип элементов массива.
//     /// </summary>
//     public FieldType ElementType { get; set; }
//
//     /// <summary>
//     /// Конфигурация для элементов.
//     /// </summary>
//     public FieldConfig ElementConfig { get; set; } = null!;
//
//     /// <summary>
//     /// Минимальное число элементов в массиве.
//     /// </summary>
//     public int? MinItems { get; set; }
//
//     /// <summary>
//     /// Максимальное число элементов в массиве.
//     /// </summary>
//     public int? MaxItems { get; set; }
//
//     /// <summary>
//     /// Уникальны ли элементы массива (по Equals).
//     /// </summary>
//     public bool UniqueItems { get; set; } = false;
//     
//     public override BsonValue GetDefaultValue()
//     {
//         // Возвращаем пустой массив по умолчанию
//         return new BsonArray();
//     }
// }