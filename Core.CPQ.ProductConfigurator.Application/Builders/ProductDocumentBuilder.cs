using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Products;

namespace Core.CPQ.ProductConfigurator.Application.Builders;

public class ProductDocumentBuilder(ProductTemplate template)
{
    private readonly ProductTemplate _template = template ?? throw new ArgumentNullException(nameof(template));
    private readonly Dictionary<string, object?> _values = new();

    public ProductDocumentBuilder WithValue(string key, object? value)
    {
        _values[key] = value;
        return this;
    }

    public List<FieldValue> Build(Guid productId, Guid companyId)
    {
        var result = new List<FieldValue>();

        foreach (var templateField in _template.Fields)
        {
            _values.TryGetValue(templateField.Key, out var value);

            var entity = FieldValue.Create(
                companyId,
                FieldValueOwnerType.Product,
                productId,
                templateField.Id);

            entity.SetValue(value);

            result.Add(entity);
        }

        return result;
    }
}
