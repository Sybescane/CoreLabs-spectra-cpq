namespace Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

public abstract class FieldConfig
{
    /// <summary>
    /// Логический тип поля
    /// </summary>
    public abstract FieldType Type { get; }
    
    /// <summary>
    /// Метод инициализации значения по умолчанию для поля данного типа
    /// </summary>
    /// <returns></returns>
    public abstract object? GetDefaultValue();
}