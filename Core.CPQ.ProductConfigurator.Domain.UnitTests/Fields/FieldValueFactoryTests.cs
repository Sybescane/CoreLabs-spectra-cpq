using Core.CPQ.ProductConfigurator.Domain.Fields;
using Core.CPQ.ProductConfigurator.Domain.Fields.FieldConfigs;
using Core.CPQ.ProductConfigurator.Domain.Products;
using Core.CPQ.ProductConfigurator.Domain.UnitTests.TestData;

namespace Core.CPQ.ProductConfigurator.Domain.UnitTests.Fields;

public class FieldValueFactoryTests
{
    [Fact]
    public void CreateDefaultValues_ForProductOwner_CreatesValuesFromFieldSchema()
    {
        var owner = DomainTestData.Product();
        var firstField = DomainTestData.FieldDefinition(
            key: "width",
            name: "Width",
            isRequired: false,
            config: new NumberFieldConfig { DefaultValue = 12 });
        var secondField = DomainTestData.FieldDefinition(
            key: "name",
            name: "Name",
            isRequired: true,
            config: new TextFieldConfig { DefaultValue = "Door" });
        var template = DomainTestData.ProductTemplate(companyId: owner.CompanyId);
        var firstTemplateField = AddField(template, firstField, isRequired: false);
        var secondTemplateField = AddField(template, secondField, isRequired: true);

        var values = FieldValueFactory.CreateDefaultValues(owner, template.Fields)
            .ToList();

        Assert.Equal(2, values.Count);
        Assert.All(values, x =>
        {
            Assert.Equal(owner.Id, x.OwnerId);
            Assert.Equal(owner.CompanyId, x.CompanyId);
            Assert.Equal(FieldValueOwnerType.Product, x.OwnerType);
            Assert.Null(x.FormId);
        });
        Assert.Equal(firstTemplateField.Id, values[0].FieldId);
        Assert.Equal(12d, values[0].GetValue());
        Assert.Equal(secondTemplateField.Id, values[1].FieldId);
        Assert.Equal("Door", values[1].GetValue());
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
