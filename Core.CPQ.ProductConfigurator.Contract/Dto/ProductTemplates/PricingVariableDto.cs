namespace Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;

public record PricingVariableDto
{
    /// <summary>
    /// Ключ для использования в формуле
    /// </summary>
    public required string Key { get; init; }

    /// <summary>
    /// Отображаемое имя
    /// </summary>
    public required string Label { get; init; }

    /// <summary>
    /// Группа (базовые / поля продукта)
    /// </summary>
    public required string Group { get; init; } // "base" | "fields"

    /// <summary>
    /// (опционально) подсказка
    /// </summary>
    public string? Description { get; init; }
}