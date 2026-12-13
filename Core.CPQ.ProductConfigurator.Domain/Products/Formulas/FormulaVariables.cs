namespace Core.CPQ.ProductConfigurator.Domain.Products.Formulas;

public sealed class FormulaVariables
{
    private readonly Dictionary<string, object?> _values;

    public FormulaVariables(IReadOnlyDictionary<string, object?> values)
    {
        _values = new Dictionary<string, object?>(
            values,
            StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyDictionary<string, object?> Values => _values;

    public bool TryGet(string name, out object? value)
    {
        return _values.TryGetValue(name, out value);
    }

    public FormulaVariables With(string name, object? value)
    {
        var values = new Dictionary<string, object?>(
            _values,
            StringComparer.OrdinalIgnoreCase)
        {
            [name] = value
        };

        return new FormulaVariables(values);
    }

    public FormulaVariables WithBaseVariables(
        int quantity,
        double basePrice)
    {
        return With("quantity", quantity)
            .With("basePrice", basePrice);
    }

    public static FormulaVariables Empty { get; } = new(new Dictionary<string, object?>());
}
