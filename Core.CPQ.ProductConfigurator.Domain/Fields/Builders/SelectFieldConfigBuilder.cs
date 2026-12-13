using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.Fields.Builders;

public class SelectFieldConfigBuilder : FieldConfigBuilderBase
{
    private readonly HashSet<string> _options = [];

    private string? _defaultOption;

    public override FieldConfig Build()
    {
        if (_options.Count == 0)
        {
            throw new InvalidOperationException(
                "Select field must contain at least one option");
        }

        if (_defaultOption is not null &&
            !_options.Contains(_defaultOption))
        {
            throw new InvalidOperationException(
                "Default option must exist in options");
        }

        return new SelectFieldConfig
        {
            Options = _options.ToList(),
            DefaultOption = _defaultOption
        };
    }

    public SelectFieldConfigBuilder WithOptions(IEnumerable<string> options)
    {
        _options.Clear();

        foreach (var option in options)
        {
            AddOption(option);
        }

        return this;
    }

    public SelectFieldConfigBuilder AddOption(string option)
    {
        if (string.IsNullOrWhiteSpace(option))
        {
            throw new ArgumentException(
                "Option cannot be empty",
                nameof(option));
        }

        _options.Add(option);

        return this;
    }

    public SelectFieldConfigBuilder WithDefaultOption(string defaultOption)
    {
        _defaultOption = defaultOption;

        return this;
    }
}