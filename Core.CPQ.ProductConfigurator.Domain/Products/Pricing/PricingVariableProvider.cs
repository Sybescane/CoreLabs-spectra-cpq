namespace Core.CPQ.ProductConfigurator.Domain.Products.Pricing;

public static class PricingVariableProvider
{
    public static string NormalizeKey(string key)
    {
        var chars = key.Select(ch => char.IsLetterOrDigit(ch) ? ch : '_').ToArray();
        var normalized = new string(chars);

        return string.IsNullOrWhiteSpace(normalized)
            ? "field"
            : normalized;
    }

    public static IReadOnlyCollection<PricingVariableDefinition> BuildAllowedVariables(ProductTemplate template)
    {
        var variables = new List<PricingVariableDefinition>
        {
            new(
                "basePrice",
                "Базовая цена",
                "base",
                "Цена, указанная в настройках продукта"),
            new(
                "quantity",
                "Количество",
                "base",
                "Количество продукта в заказе")
        };

        foreach (var field in template.Fields)
        {
            variables.Add(new PricingVariableDefinition(
                NormalizeKey(field.Key),
                field.Name,
                "fields",
                $"Поле продукта «{field.Name}»"));
        }

        return variables;
    }
}
