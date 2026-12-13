namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public enum FieldStorageType
{
    /// <summary>
    /// Текстовое поле
    /// </summary>
    Text,

    /// <summary>
    /// Число с плавающей точкой
    /// </summary>
    Number,

    /// <summary>
    /// Чекбокс
    /// </summary>
    Boolean,

    /// <summary>
    /// Дата
    /// </summary>
    Date,

    /// <summary>
    /// Jsonb
    /// </summary>
    Jsonb
}
