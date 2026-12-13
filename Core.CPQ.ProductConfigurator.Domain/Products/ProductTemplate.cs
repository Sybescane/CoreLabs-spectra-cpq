using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Fields.Validation;

namespace Core.CPQ.ProductConfigurator.Domain.Products;

public class ProductTemplate
{
    private readonly List<FieldDefinition> _fields = [];

    private readonly List<ProductDependencyRule> _dependencyRules = [];

    private ProductTemplate()
    {
    }

    public ProductTemplate(
        Guid id,
        Guid companyId,
        Guid categoryId,
        string name,
        int version,
        ProductPricing pricing,
        IEnumerable<FieldDefinition>? fields = null,
        IEnumerable<ProductDependencyRule>? dependencyRules = null)
    {
        if (id == Guid.Empty)
            throw new ArgumentException("Product template id is empty", nameof(id));

        if (companyId == Guid.Empty)
            throw new ArgumentException("Company id is empty", nameof(companyId));

        if (categoryId == Guid.Empty)
            throw new ArgumentException("Category id is empty", nameof(categoryId));

        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Product template name is empty", nameof(name));

        if (version <= 0)
            throw new ArgumentException("Version must be greater than zero", nameof(version));

        Id = id;
        CompanyId = companyId;
        CategoryId = categoryId;
        Name = name.Trim();
        Version = version;
        Pricing = pricing ?? throw new ArgumentNullException(nameof(pricing));

        if (fields is not null)
            _fields.AddRange(fields.OrderBy(x => x.Order));

        if (dependencyRules is not null)
            _dependencyRules.AddRange(dependencyRules);

        EnsureFieldsAreValid();
    }

    public Guid Id { get; private set; }

    public Guid CompanyId { get; private set; }

    public Guid CategoryId { get; private set; }

    public string Name { get; private set; } = null!;

    public int Version { get; private set; }

    public ProductPricing Pricing { get; private set; } = null!;

    public IReadOnlyCollection<FieldDefinition> Fields => _fields;

    public IReadOnlyCollection<ProductDependencyRule> DependencyRules => _dependencyRules;

    public static ProductTemplate Create(
        Guid companyId,
        Guid categoryId,
        IEnumerable<string> existingNames)
    {
        if (companyId == Guid.Empty)
            throw new ArgumentException("Company id is empty", nameof(companyId));

        if (categoryId == Guid.Empty)
            throw new ArgumentException("Category id is empty", nameof(categoryId));

        return new ProductTemplate(
            id: Guid.NewGuid(),
            companyId: companyId,
            categoryId: categoryId,
            name: GenerateUniqueName(existingNames),
            version: 1,
            pricing: ProductPricing.Create(),
            fields: [],
            dependencyRules: []);
    }

    public void Rename(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
            throw new ArgumentException("Name is empty", nameof(name));

        Name = name.Trim();
    }

    public void ChangePricing(ProductPricing pricing)
    {
        Pricing = pricing ?? throw new ArgumentNullException(nameof(pricing));
    }

    public FieldDefinition AddDefaultField(
        FieldType type,
        FieldSchemaValidator schemaValidator)
    {
        return AddField(
            GenerateDefaultFieldKey(type),
            GetDefaultFieldName(type),
            description: null,
            isRequired: false,
            CreateDefaultConfig(type),
            schemaValidator);
    }

    public FieldDefinition AddField(
        string key,
        string name,
        string? description,
        bool isRequired,
        FieldConfig config,
        FieldSchemaValidator schemaValidator)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(schemaValidator);

        EnsureFieldKeyIsUnique(key);

        var order = _fields.Count == 0
            ? 0
            : _fields.Max(x => x.Order) + 1;

        var templateField = FieldDefinition.Create(
            key,
            name,
            description,
            isRequired,
            config,
            order);

        schemaValidator.Validate(_fields.Append(templateField));

        _fields.Add(templateField);

        return templateField;
    }

    public FieldDefinition UpdateField(
        Guid fieldId,
        string key,
        string name,
        string? description,
        bool isRequired,
        FieldConfig config,
        FieldSchemaValidator schemaValidator)
    {
        ArgumentNullException.ThrowIfNull(config);
        ArgumentNullException.ThrowIfNull(schemaValidator);

        EnsureFieldKeyIsUnique(key, fieldId);

        var field = GetField(fieldId);

        var updatedField = FieldDefinition.Restore(
            field.Id,
            key,
            name,
            description,
            isRequired,
            config,
            field.Order);

        schemaValidator.Validate(_fields.Select(currentField =>
            currentField.Id == fieldId ? updatedField : currentField));

        field.Update(
            key,
            name,
            description,
            isRequired,
            config);

        return field;
    }

    public FieldDefinition RemoveField(Guid fieldId)
    {
        var field = GetField(fieldId);

        _fields.Remove(field);

        ReorderFields();

        return field;
    }

    public void ChangeFieldRequired(Guid fieldId, bool isRequired)
    {
        var field = _fields.FirstOrDefault(x => x.Id == fieldId);

        if (field is null)
            throw new InvalidOperationException("Field not found");

        field.Update(
            field.Key,
            field.Name,
            field.Description,
            isRequired,
            field.Config);
    }

    public void MoveField(Guid fieldId, int newOrder)
    {
        var field = _fields.FirstOrDefault(x => x.Id == fieldId);

        if (field is null)
            throw new InvalidOperationException("Field not found");

        if (newOrder < 0 || newOrder >= _fields.Count)
            throw new ArgumentException("Invalid field order", nameof(newOrder));

        var ordered = _fields
            .OrderBy(x => x.Order)
            .ToList();

        ordered.Remove(field);
        ordered.Insert(newOrder, field);

        for (var i = 0; i < ordered.Count; i++)
            ordered[i].ChangeOrder(i);
    }
    
    public void ChangeCategory(ProductCategory category)
    {
        if (category is null)
            throw new ArgumentNullException(nameof(category));

        if (category.CompanyId != CompanyId)
            throw new InvalidOperationException("Category belongs to another company");

        CategoryId = category.Id;
    }

    private void ReorderFields()
    {
        var ordered = _fields
            .OrderBy(x => x.Order)
            .ToList();

        for (var i = 0; i < ordered.Count; i++)
            ordered[i].ChangeOrder(i);
    }

    private void EnsureFieldsAreValid()
    {
        var hasDuplicatedFieldIds = _fields
            .GroupBy(x => x.Id)
            .Any(x => x.Count() > 1);

        if (hasDuplicatedFieldIds)
            throw new InvalidOperationException("Product template contains duplicated fields");

        var hasDuplicatedKeys = _fields
            .GroupBy(x => x.Key, StringComparer.OrdinalIgnoreCase)
            .Any(x => x.Count() > 1);

        if (hasDuplicatedKeys)
            throw new InvalidOperationException("Product template contains duplicated field keys");

        var hasDuplicatedOrders = _fields
            .GroupBy(x => x.Order)
            .Any(x => x.Count() > 1);

        if (hasDuplicatedOrders)
            throw new InvalidOperationException("Product template contains duplicated field orders");
    }

    private FieldDefinition GetField(Guid fieldId)
    {
        return _fields.FirstOrDefault(x => x.Id == fieldId)
               ?? throw new InvalidOperationException("Field not found");
    }

    private void EnsureFieldKeyIsUnique(
        string key,
        Guid? excludeFieldId = null)
    {
        if (string.IsNullOrWhiteSpace(key))
            throw new ArgumentException("Field key is empty", nameof(key));

        if (_fields.Any(x =>
                (!excludeFieldId.HasValue || x.Id != excludeFieldId.Value) &&
                x.Key.Equals(key.Trim(), StringComparison.OrdinalIgnoreCase)))
        {
            throw new InvalidOperationException(
                $"Field with key '{key.Trim()}' already exists in product template");
        }
    }

    private static string GenerateDefaultFieldKey(FieldType type)
    {
        return $"{type.ToString().ToLower()}_{Guid.NewGuid():N}".Substring(0, 12);
    }

    private static FieldConfig CreateDefaultConfig(FieldType type)
    {
        return type switch
        {
            FieldType.Text => new TextFieldConfig(),
            FieldType.Number => new NumberFieldConfig(),
            FieldType.Switch => new SwitchFieldConfig(),
            FieldType.Select => new SelectFieldConfig { Options = ["По умолчанию"] },
            FieldType.Date => new DateTimeFieldConfig(),
            FieldType.User => new UserFieldConfig(),
            _ => throw new InvalidOperationException($"Unsupported field type {type}")
        };
    }

    private static string GetDefaultFieldName(FieldType type)
    {
        return type switch
        {
            FieldType.Text => "Текст",
            FieldType.Number => "Число",
            FieldType.Switch => "Флаг",
            FieldType.Select => "Выбор",
            FieldType.Date => "Дата",
            FieldType.User => "Пользователь",
            _ => "Поле"
        };
    }

    private static string GenerateUniqueName(IEnumerable<string> existingNames)
    {
        const string defaultName = "Новый продукт";

        var names = existingNames.ToList();

        if (names.Count == 0)
            return defaultName;

        var max = 0;
        var hasDefaultName = false;

        foreach (var name in names)
        {
            if (name == defaultName)
            {
                hasDefaultName = true;
                continue;
            }

            if (!name.StartsWith(defaultName, StringComparison.OrdinalIgnoreCase))
                continue;

            var suffix = name
                .Substring(defaultName.Length)
                .Trim();

            if (int.TryParse(suffix, out var n))
                max = Math.Max(max, n);
        }

        if (!hasDefaultName && max == 0)
            return defaultName;

        return max == 0
            ? $"{defaultName} 1"
            : $"{defaultName} {max + 1}";
    }
}
