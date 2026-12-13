namespace Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

/// <summary>
/// Конфиг для булевого поля (чекбокс).
/// Используется с <see cref="FieldType.Switch"/>
/// </summary>
public class SwitchFieldConfig : FieldConfig
{
    public override FieldType Type => FieldType.Switch;

    /// <summary>Значение по умолчанию</summary>
    public bool? DefaultValue { get; set; }
    
    public override object? GetDefaultValue()
    {
        return DefaultValue ?? false;
    }
}