using System.ComponentModel.DataAnnotations;
using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Products;

public class ProductTemplateTests
{
    [Fact]
    public void PrivateConstructor_CanBeUsedByMaterializer()
    {
        MaterializerAssert.CanCreate<ProductTemplate>();
    }

    [Fact]
    public void Constructor_WithValidValues_CreatesTemplateAndOrdersFields()
    {
        var id = Guid.NewGuid();
        var categoryId = Guid.NewGuid();
        var pricing = new ProductPricing(100, "basePrice * quantity", PricingMode.Formula);
        var firstField = CreateTemplateField(order: 1, key: "height");
        var secondField = CreateTemplateField(order: 0, key: "width");
        var dependencyRule = ProductDependencyRule.Create(id, Guid.NewGuid(), "quantity", null);

        var template = new ProductTemplate(
            id,
            TestIds.CompanyId,
            categoryId,
            "  Window  ",
            version: 2,
            pricing,
            [firstField, secondField],
            [dependencyRule]);

        Assert.Equal(id, template.Id);
        Assert.Equal(TestIds.CompanyId, template.CompanyId);
        Assert.Equal(categoryId, template.CategoryId);
        Assert.Equal("Window", template.Name);
        Assert.Equal(2, template.Version);
        Assert.Same(pricing, template.Pricing);
        Assert.Equal([secondField, firstField], template.Fields);
        Assert.Equal([dependencyRule], template.DependencyRules);
    }

    [Fact]
    public void Constructor_WithNullFieldsAndDependencyRules_CreatesEmptyCollections()
    {
        var template = new ProductTemplate(
            Guid.NewGuid(),
            TestIds.CompanyId,
            TestIds.CategoryId,
            "Window",
            version: 1,
            ProductPricing.Create());

        Assert.Empty(template.Fields);
        Assert.Empty(template.DependencyRules);
    }

    [Fact]
    public void Constructor_WithEmptyId_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            new ProductTemplate(
                Guid.Empty,
                TestIds.CompanyId,
                TestIds.CategoryId,
                "Window",
                version: 1,
                ProductPricing.Create()));

        Assert.Equal("id", ex.ParamName);
    }

    [Fact]
    public void Constructor_WithEmptyCompanyId_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            new ProductTemplate(
                Guid.NewGuid(),
                Guid.Empty,
                TestIds.CategoryId,
                "Window",
                version: 1,
                ProductPricing.Create()));

        Assert.Equal("companyId", ex.ParamName);
    }

    [Fact]
    public void Constructor_WithEmptyCategoryId_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            new ProductTemplate(
                Guid.NewGuid(),
                TestIds.CompanyId,
                Guid.Empty,
                "Window",
                version: 1,
                ProductPricing.Create()));

        Assert.Equal("categoryId", ex.ParamName);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_WithBlankName_ThrowsArgumentException(string? name)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            new ProductTemplate(
                Guid.NewGuid(),
                TestIds.CompanyId,
                TestIds.CategoryId,
                name!,
                version: 1,
                ProductPricing.Create()));

        Assert.Equal("name", ex.ParamName);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Constructor_WithNonPositiveVersion_ThrowsArgumentException(int version)
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            new ProductTemplate(
                Guid.NewGuid(),
                TestIds.CompanyId,
                TestIds.CategoryId,
                "Window",
                version,
                ProductPricing.Create()));

        Assert.Equal("version", ex.ParamName);
    }

    [Fact]
    public void Constructor_WithNullPricing_ThrowsArgumentNullException()
    {
        var ex = Assert.Throws<ArgumentNullException>(() =>
            new ProductTemplate(
                Guid.NewGuid(),
                TestIds.CompanyId,
                TestIds.CategoryId,
                "Window",
                version: 1,
                pricing: null!));

        Assert.Equal("pricing", ex.ParamName);
    }

    [Fact]
    public void Constructor_WithDuplicatedFieldIds_ThrowsInvalidOperationException()
    {
        var fieldId = Guid.NewGuid();
        var fields = new[]
        {
            CreateTemplateField(fieldId: fieldId, key: "width", order: 0),
            CreateTemplateField(fieldId: fieldId, key: "height", order: 1)
        };

        var ex = Assert.Throws<InvalidOperationException>(() =>
            CreateTemplate(fields: fields));

        Assert.Equal("Product template contains duplicated fields", ex.Message);
    }

    [Fact]
    public void Constructor_WithDuplicatedFieldKeys_ThrowsInvalidOperationException()
    {
        var fields = new[]
        {
            CreateTemplateField(key: "width", order: 0),
            CreateTemplateField(key: "WIDTH", order: 1)
        };

        var ex = Assert.Throws<InvalidOperationException>(() =>
            CreateTemplate(fields: fields));

        Assert.Equal("Product template contains duplicated field keys", ex.Message);
    }

    [Fact]
    public void Constructor_WithDuplicatedFieldOrders_ThrowsInvalidOperationException()
    {
        var fields = new[]
        {
            CreateTemplateField(key: "width", order: 0),
            CreateTemplateField(key: "height", order: 0)
        };

        var ex = Assert.Throws<InvalidOperationException>(() =>
            CreateTemplate(fields: fields));

        Assert.Equal("Product template contains duplicated field orders", ex.Message);
    }

    [Fact]
    public void Create_WithNoExistingNames_UsesDefaultName()
    {
        var template = ProductTemplate.Create(
            TestIds.CompanyId,
            TestIds.CategoryId,
            []);

        Assert.NotEqual(Guid.Empty, template.Id);
        Assert.Equal(TestIds.CompanyId, template.CompanyId);
        Assert.Equal(TestIds.CategoryId, template.CategoryId);
        Assert.Equal("Новый продукт", template.Name);
        Assert.Equal(1, template.Version);
        Assert.Empty(template.Fields);
        Assert.Empty(template.DependencyRules);
        Assert.Equal(PricingMode.Simple, template.Pricing.PricingMode);
    }

    [Fact]
    public void Create_WithEmptyCompanyId_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            ProductTemplate.Create(Guid.Empty, TestIds.CategoryId, []));

        Assert.Equal("companyId", ex.ParamName);
    }

    [Fact]
    public void Create_WithEmptyCategoryId_ThrowsArgumentException()
    {
        var ex = Assert.Throws<ArgumentException>(() =>
            ProductTemplate.Create(TestIds.CompanyId, Guid.Empty, []));

        Assert.Equal("categoryId", ex.ParamName);
    }

    [Fact]
    public void Create_WhenExistingNamesDoNotContainDefaultName_UsesDefaultName()
    {
        var template = ProductTemplate.Create(
            TestIds.CompanyId,
            TestIds.CategoryId,
            ["Door", "Window"]);

        Assert.Equal("Новый продукт", template.Name);
    }

    [Fact]
    public void Create_WhenDefaultNameExists_AppendsOne()
    {
        var template = ProductTemplate.Create(
            TestIds.CompanyId,
            TestIds.CategoryId,
            ["Новый продукт"]);

        Assert.Equal("Новый продукт 1", template.Name);
    }

    [Fact]
    public void Create_WhenNumberedNamesExist_UsesNextNumber()
    {
        var template = ProductTemplate.Create(
            TestIds.CompanyId,
            TestIds.CategoryId,
            ["Новый продукт", "Новый продукт 1", "Новый продукт 7", "Новый продукт abc"]);

        Assert.Equal("Новый продукт 8", template.Name);
    }

    [Fact]
    public void Create_WhenOnlyNumberedNamesExist_UsesNextNumber()
    {
        var template = ProductTemplate.Create(
            TestIds.CompanyId,
            TestIds.CategoryId,
            ["Новый продукт 2"]);

        Assert.Equal("Новый продукт 3", template.Name);
    }

    [Fact]
    public void Create_SkipsNamesWithDifferentPrefix()
    {
        var template = ProductTemplate.Create(
            TestIds.CompanyId,
            TestIds.CategoryId,
            ["Продукт 10"]);

        Assert.Equal("Новый продукт", template.Name);
    }

    [Fact]
    public void Rename_WithValidName_TrimsAndUpdatesName()
    {
        var template = CreateTemplate();

        template.Rename("  Door  ");

        Assert.Equal("Door", template.Name);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Rename_WithBlankName_ThrowsArgumentException(string? name)
    {
        var template = CreateTemplate();

        var ex = Assert.Throws<ArgumentException>(() =>
            template.Rename(name!));

        Assert.Equal("name", ex.ParamName);
    }

    [Fact]
    public void ChangePricing_WithPricing_UpdatesPricing()
    {
        var template = CreateTemplate();
        var pricing = new ProductPricing(100, null, PricingMode.Simple);

        template.ChangePricing(pricing);

        Assert.Same(pricing, template.Pricing);
    }

    [Fact]
    public void ChangePricing_WithNullPricing_ThrowsArgumentNullException()
    {
        var template = CreateTemplate();

        var ex = Assert.Throws<ArgumentNullException>(() =>
            template.ChangePricing(null!));

        Assert.Equal("pricing", ex.ParamName);
    }

    [Fact]
    public void AddField_WithFirstField_AddsFieldWithZeroOrder()
    {
        var template = CreateTemplate();
        var field = CreateField("width");

        var added = AddField(template, field, isRequired: true);

        var templateField = Assert.Single(template.Fields);
        Assert.Equal(added.Id, templateField.Id);
        Assert.Equal(field.Key, templateField.Key);
        Assert.Equal(field.Name, templateField.Name);
        Assert.Equal(field.Description, templateField.Description);
        Assert.Equal(field.Config, templateField.Config);
        Assert.Equal(0, templateField.Order);
        Assert.True(templateField.IsRequired);
    }

    [Fact]
    public void AddField_WithSecondField_AddsFieldAfterExistingFields()
    {
        var template = CreateTemplate();
        var first = CreateField("width");
        var second = CreateField("height");
        AddField(template, first, isRequired: false);

        AddField(template, second, isRequired: false);

        Assert.Equal([0, 1], template.Fields.OrderBy(x => x.Order).Select(x => x.Order));
    }

    [Fact]
    public void AddField_WithInvalidSchema_DoesNotChangeFields()
    {
        var template = CreateTemplate();

        Assert.Throws<ValidationException>(() =>
            template.AddField(
                "width",
                "Width",
                description: null,
                isRequired: false,
                config: new TextFieldConfig { MinLength = 10, MaxLength = 5 },
                DomainTestData.FieldSchemaValidator()));

        Assert.Empty(template.Fields);
    }

    [Fact]
    public void UpdateField_WithInvalidSchema_DoesNotChangeField()
    {
        var template = CreateTemplate();
        var originalConfig = new TextFieldConfig { MinLength = 1, MaxLength = 10 };
        var field = template.AddField(
            "width",
            "Width",
            description: null,
            isRequired: false,
            originalConfig,
            DomainTestData.FieldSchemaValidator());

        Assert.Throws<ValidationException>(() =>
            template.UpdateField(
                field.Id,
                "updated-width",
                "Updated width",
                description: "Updated description",
                isRequired: true,
                config: new TextFieldConfig { MinLength = 10, MaxLength = 5 },
                DomainTestData.FieldSchemaValidator()));

        Assert.Equal("width", field.Key);
        Assert.Equal("Width", field.Name);
        Assert.Null(field.Description);
        Assert.False(field.IsRequired);
        Assert.Same(originalConfig, field.Config);
    }

    [Fact]
    public void AddField_WithNullConfig_ThrowsArgumentNullException()
    {
        var template = CreateTemplate();

        var ex = Assert.Throws<ArgumentNullException>(() =>
            template.AddField(
                "width",
                "Width",
                description: null,
                isRequired: false,
                config: null!,
                DomainTestData.FieldSchemaValidator()));

        Assert.Equal("config", ex.ParamName);
    }

    [Fact]
    public void AddField_WithEmptyKey_ThrowsArgumentException()
    {
        var template = CreateTemplate();

        var ex = Assert.Throws<ArgumentException>(() =>
            template.AddField(
                " ",
                "Width",
                description: null,
                isRequired: false,
                CreateField("width").Config,
                DomainTestData.FieldSchemaValidator()));

        Assert.Equal("key", ex.ParamName);
    }

    [Fact]
    public void AddField_WithAlreadyAddedField_ThrowsInvalidOperationException()
    {
        var template = CreateTemplate();
        var field = CreateField("width");
        AddField(template, field, isRequired: false);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            AddField(template, field, isRequired: false));

        Assert.Equal("Field with key 'width' already exists in product template", ex.Message);
    }

    [Fact]
    public void AddField_WithDuplicatedKeyIgnoringCase_ThrowsInvalidOperationException()
    {
        var template = CreateTemplate();
        AddField(template, CreateField("width"), isRequired: false);

        var ex = Assert.Throws<InvalidOperationException>(() =>
            AddField(template, CreateField("WIDTH"), isRequired: false));

        Assert.Equal("Field with key 'WIDTH' already exists in product template", ex.Message);
    }

    [Fact]
    public void RemoveField_WithExistingField_RemovesFieldAndReordersRemainingFields()
    {
        var template = CreateTemplate();
        var first = CreateField("width");
        var second = CreateField("height");
        var third = CreateField("depth");
        AddField(template, first, isRequired: false);
        var secondField = AddField(template, second, isRequired: false);
        AddField(template, third, isRequired: false);

        template.RemoveField(secondField.Id);

        Assert.Equal(
            [("width", 0), ("depth", 1)],
            template.Fields
                .OrderBy(x => x.Order)
                .Select(x => (x.Key, x.Order)));
    }

    [Fact]
    public void RemoveField_WithUnknownField_ThrowsInvalidOperationException()
    {
        var template = CreateTemplate();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.RemoveField(Guid.NewGuid()));

        Assert.Equal("Field not found", ex.Message);
    }

    [Fact]
    public void ChangeFieldRequired_WithExistingField_UpdatesRequiredFlag()
    {
        var template = CreateTemplate();
        var field = CreateField("width");
        var added = AddField(template, field, isRequired: false);

        template.ChangeFieldRequired(added.Id, isRequired: true);

        Assert.True(Assert.Single(template.Fields).IsRequired);
    }

    [Fact]
    public void ChangeFieldRequired_WithUnknownField_ThrowsInvalidOperationException()
    {
        var template = CreateTemplate();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.ChangeFieldRequired(Guid.NewGuid(), isRequired: true));

        Assert.Equal("Field not found", ex.Message);
    }

    [Fact]
    public void MoveField_WithExistingField_ChangesFieldOrders()
    {
        var template = CreateTemplate();
        var first = CreateField("width");
        var second = CreateField("height");
        var third = CreateField("depth");
        AddField(template, first, isRequired: false);
        AddField(template, second, isRequired: false);
        var thirdField = AddField(template, third, isRequired: false);

        template.MoveField(thirdField.Id, newOrder: 0);

        Assert.Equal(
            [("depth", 0), ("width", 1), ("height", 2)],
            template.Fields
                .OrderBy(x => x.Order)
                .Select(x => (x.Key, x.Order)));
    }

    [Fact]
    public void MoveField_WithUnknownField_ThrowsInvalidOperationException()
    {
        var template = CreateTemplate();

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.MoveField(Guid.NewGuid(), newOrder: 0));

        Assert.Equal("Field not found", ex.Message);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1)]
    public void MoveField_WithInvalidOrder_ThrowsArgumentException(int newOrder)
    {
        var template = CreateTemplate();
        var field = CreateField("width");
        var added = AddField(template, field, isRequired: false);

        var ex = Assert.Throws<ArgumentException>(() =>
            template.MoveField(added.Id, newOrder));

        Assert.Equal("newOrder", ex.ParamName);
    }

    [Fact]
    public void ChangeCategory_WithValidCategory_UpdatesCategoryId()
    {
        var template = CreateTemplate();
        var category = ProductCategory.Create(TestIds.CompanyId, "Doors");

        template.ChangeCategory(category);

        Assert.Equal(category.Id, template.CategoryId);
    }

    [Fact]
    public void ChangeCategory_WithNullCategory_ThrowsArgumentNullException()
    {
        var template = CreateTemplate();

        var ex = Assert.Throws<ArgumentNullException>(() =>
            template.ChangeCategory(null!));

        Assert.Equal("category", ex.ParamName);
    }

    [Fact]
    public void ChangeCategory_WithCategoryFromAnotherCompany_ThrowsInvalidOperationException()
    {
        var template = CreateTemplate();
        var category = ProductCategory.Create(TestIds.AnotherCompanyId, "Doors");

        var ex = Assert.Throws<InvalidOperationException>(() =>
            template.ChangeCategory(category));

        Assert.Equal("Category belongs to another company", ex.Message);
    }

    private static ProductTemplate CreateTemplate(
        IEnumerable<FieldDefinition>? fields = null,
        IEnumerable<ProductDependencyRule>? dependencyRules = null)
    {
        return DomainTestData.ProductTemplate(
            fields: fields,
            dependencyRules: dependencyRules);
    }

    private static FieldDefinition CreateField(string key)
    {
        return DomainTestData.FieldDefinition(key: key);
    }

    private static FieldDefinition CreateTemplateField(
        int order,
        string key,
        Guid? fieldId = null)
    {
        return DomainTestData.FieldDefinition(
            key: key,
            id: fieldId,
            order: order);
    }

    private static FieldDefinition AddField(
        ProductTemplate template,
        FieldDefinition field,
        bool isRequired)
    {
        return template.AddField(
            field.Key,
            field.Name,
            field.Description,
            isRequired,
            field.Config,
            DomainTestData.FieldSchemaValidator());
    }
}
