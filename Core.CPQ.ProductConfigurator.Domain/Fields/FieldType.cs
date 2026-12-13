namespace Core.CPQ.ProductConfigurator.Domain.Fields;

public enum FieldType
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
    Switch,
    
    /// <summary>
    /// Перечисление
    /// </summary>
    Select,
    
    // /// <summary>
    // /// Объект со вложенными полями
    // /// </summary>
    // Object,
    //
    // /// <summary>
    // /// Массив
    // /// </summary>
    // Array,
    
    /// <summary>
    /// Дата
    /// </summary>
    Date,
    
    /// <summary>
    /// Пользователь
    /// </summary>
    User
}