namespace Core.CPQ.Framework.Features;

public sealed record SystemFeatureDefinition
{
    public SystemFeatureDefinition(
        string id,
        string module,
        string name,
        string description)
    {
        Id = NormalizeRequired(id, nameof(id));
        Module = NormalizeRequired(module, nameof(module));
        Name = NormalizeRequired(name, nameof(name));
        Description = NormalizeRequired(description, nameof(description));
    }

    public string Id { get; init; }

    public string Module { get; init; }

    public string Name { get; init; }

    public string Description { get; init; }

    private static string NormalizeRequired(string value, string parameterName)
    {
        if (string.IsNullOrWhiteSpace(value))
            throw new ArgumentException("System feature value is required.", parameterName);

        return value.Trim();
    }
}
