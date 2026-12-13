using Core.CPQ.ProductConfigurator.Application.Configurator;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.Builders;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Products;

namespace Core.CPQ.ProductConfigurator.Application.Builders;

public class ProductTemplateBuilder(FieldConfigBuilderRegistry registry)
{
    private readonly List<FieldSpec> _fields = [];
    private string? _name;
    private Guid? _categoryId;
    private Guid? _companyId;

    public ProductTemplateBuilder WithMeta(string name, Guid categoryId, Guid companyId)
    {
        _name = name;
        _categoryId = categoryId;
        _companyId = companyId;
        return this;
    }

    public ProductTemplateBuilder AddField(
        FieldType fieldType,
        string key,
        string name,
        bool isRequired,
        Action<FieldConfigBuilderBase>? configure = null)
    {
        var builder = registry.GetBuilder(fieldType);
        configure?.Invoke(builder);

        var config = builder.Build();

        _fields.Add(new FieldSpec(
            key,
            name,
            isRequired,
            config));

        return this;
    }

    public ProductTemplate Build()
    {
        if (string.IsNullOrWhiteSpace(_name) || _categoryId is null || _companyId is null)
            throw new InvalidOperationException("ProductTemplateBuilder: не указаны метаданные шаблона");

        var templateId = Guid.NewGuid();
        var companyId = _companyId.Value;

        var templateFields = _fields
            .Select((field, index) => FieldDefinition.Restore(
                Guid.NewGuid(),
                field.Key,
                field.Name,
                description: null,
                field.IsRequired,
                field.Config,
                index))
            .ToList();

        return new ProductTemplate(
            templateId,
            companyId,
            _categoryId.Value,
            _name!,
            1,
            ProductPricing.Create(),
            templateFields,
            []);
    }

    private sealed record FieldSpec(
        string Key,
        string Name,
        bool IsRequired,
        FieldConfig Config);
}
