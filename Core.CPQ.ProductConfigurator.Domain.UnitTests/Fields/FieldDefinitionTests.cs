using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Fields;

public class FieldDefinitionTests
{
    [Fact]
    public void Create_WithValidValues_CreatesFieldDefinition()
    {
        var config = new TextFieldConfig { DefaultValue = "default" };

        var field = FieldDefinition.Create(
            "  width  ",
            "  Width  ",
            "Description",
            isRequired: true,
            config,
            order: 2);

        Assert.NotEqual(Guid.Empty, field.Id);
        Assert.Equal("width", field.Key);
        Assert.Equal("Width", field.Name);
        Assert.Equal("Description", field.Description);
        Assert.True(field.IsRequired);
        Assert.Same(config, field.Config);
        Assert.Equal(FieldType.Text, field.Type);
        Assert.Equal(2, field.Order);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithBlankKey_ThrowsArgumentException(string? key)
    {
        Assert.Throws<ArgumentException>(() =>
            FieldDefinition.Create(
                key!,
                "Width",
                description: null,
                isRequired: true,
                new TextFieldConfig(),
                order: 0));
    }

    [Fact]
    public void Restore_PreservesIdentityAndOrder()
    {
        var id = Guid.NewGuid();

        var field = FieldDefinition.Restore(
            id,
            "width",
            "Width",
            description: null,
            isRequired: false,
            new NumberFieldConfig(),
            order: 3);

        Assert.Equal(id, field.Id);
        Assert.Equal(FieldType.Number, field.Type);
        Assert.Equal(3, field.Order);
    }

    [Fact]
    public void Copy_CreatesNewDefinitionWithSameData()
    {
        var field = CreateTextField();

        var copy = field.Copy();

        Assert.NotEqual(field.Id, copy.Id);
        Assert.Equal(field.Key, copy.Key);
        Assert.Equal(field.Name, copy.Name);
        Assert.Equal(field.Description, copy.Description);
        Assert.Equal(field.IsRequired, copy.IsRequired);
        Assert.Same(field.Config, copy.Config);
        Assert.Equal(field.Order, copy.Order);
    }

    [Fact]
    public void Update_ChangesEditableProperties()
    {
        var field = CreateTextField();
        var config = new TextFieldConfig { MaxLength = 100 };

        field.Update(
            "height",
            "Height",
            "New description",
            isRequired: false,
            config);

        Assert.Equal("height", field.Key);
        Assert.Equal("Height", field.Name);
        Assert.Equal("New description", field.Description);
        Assert.False(field.IsRequired);
        Assert.Same(config, field.Config);
    }

    [Fact]
    public void Update_WithDifferentLogicalType_ThrowsInvalidOperationException()
    {
        var field = CreateTextField();

        var exception = Assert.Throws<InvalidOperationException>(() =>
            field.Update(
                "height",
                "Height",
                description: null,
                isRequired: false,
                new NumberFieldConfig()));

        Assert.Equal(
            "Cannot change field logical type from Text to Number",
            exception.Message);
    }

    private static FieldDefinition CreateTextField()
    {
        return FieldDefinition.Create(
            "width",
            "Width",
            "Description",
            isRequired: true,
            new TextFieldConfig(),
            order: 1);
    }
}
