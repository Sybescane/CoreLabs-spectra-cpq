using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.Products.Pricing;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Products.Pricing;

public class PricingVariableProviderTests
{
    [Theory]
    [InlineData("width", "width")]
    [InlineData("frame-width", "frame_width")]
    [InlineData("field name!", "field_name_")]
    [InlineData("***", "___")]
    [InlineData("   ", "___")]
    [InlineData("", "field")]
    public void NormalizeKey_ReplacesNonLetterOrDigitCharacters(
        string key,
        string expected)
    {
        Assert.Equal(expected, PricingVariableProvider.NormalizeKey(key));
    }

    [Fact]
    public void BuildAllowedVariables_IncludesBaseVariablesAndTemplateFields()
    {
        var templateId = Guid.NewGuid();
        var width = DomainTestData.FieldDefinition(
            key: "frame-width",
            name: "Frame Width");
        var height = DomainTestData.FieldDefinition(
            key: "height",
            name: "Height");
        var template = DomainTestData.ProductTemplate(
            id: templateId,
            fields:
            [
                FieldDefinition.Create(
                    width.Key,
                    width.Name,
                    width.Description,
                    isRequired: false,
                    config: width.Config,
                    order: 0),
                FieldDefinition.Create(
                    height.Key,
                    height.Name,
                    height.Description,
                    isRequired: false,
                    config: height.Config,
                    order: 1)
            ]);

        var variables = PricingVariableProvider.BuildAllowedVariables(template);

        Assert.Contains(variables, x =>
            x.Key == "basePrice" &&
            x.Label == "Базовая цена" &&
            x.Group == "base");
        Assert.Contains(variables, x =>
            x.Key == "quantity" &&
            x.Label == "Количество" &&
            x.Group == "base");
        Assert.Contains(variables, x =>
            x.Key == "frame_width" &&
            x.Label == "Frame Width" &&
            x.Group == "fields" &&
            x.Description == "Поле продукта «Frame Width»");
        Assert.Contains(variables, x => x.Key == "height");
    }
}
