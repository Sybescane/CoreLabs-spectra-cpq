namespace Core.CPQ.ProductConfigurator.Domain.Products;

public class ProductDependencyRule
{
    private ProductDependencyRule()
    {
    }

    public Guid Id { get; private set; }

    public Guid ProductTemplateId { get; private set; }

    /// <summary>
    /// Какой шаблон добавляем
    /// </summary>
    public Guid TargetProductTemplateId { get; private set; }

    /// <summary>
    /// Формула количества
    /// </summary>
    public string QuantityFormula { get; private set; } = null!;

    /// <summary>
    /// Условие применения
    /// </summary>
    public string? ConditionFormula { get; private set; }

    public static ProductDependencyRule Create(
        Guid productTemplateId,
        Guid targetProductTemplateId,
        string quantityFormula,
        string? conditionFormula)
    {
        if (productTemplateId == Guid.Empty)
            throw new ArgumentException(
                "Product template id is empty");

        if (targetProductTemplateId == Guid.Empty)
            throw new ArgumentException(
                "Target product template id is empty");

        if (string.IsNullOrWhiteSpace(quantityFormula))
            throw new ArgumentException(
                "Quantity formula is empty");

        return new ProductDependencyRule
        {
            Id = Guid.NewGuid(),
            ProductTemplateId = productTemplateId,
            TargetProductTemplateId = targetProductTemplateId,
            QuantityFormula = quantityFormula.Trim(),
            ConditionFormula = string.IsNullOrWhiteSpace(conditionFormula)
                ? null
                : conditionFormula.Trim()
        };
    }

    public static ProductDependencyRule Restore(
        Guid id,
        Guid productTemplateId,
        Guid targetProductTemplateId,
        string quantityFormula,
        string? conditionFormula)
    {
        var rule = Create(
            productTemplateId,
            targetProductTemplateId,
            quantityFormula,
            conditionFormula);

        rule.Id = id;

        return rule;
    }

    public void ChangeQuantityFormula(string formula)
    {
        if (string.IsNullOrWhiteSpace(formula))
            throw new ArgumentException(
                "Quantity formula is empty");

        QuantityFormula = formula.Trim();
    }

    public void ChangeConditionFormula(string? formula)
    {
        ConditionFormula = string.IsNullOrWhiteSpace(formula)
            ? null
            : formula.Trim();
    }
}
