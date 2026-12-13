namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class ProductTemplateFieldEntity : FieldDefinitionEntity
{
    public Guid ProductTemplateId { get; set; }

    public ProductTemplateEntity ProductTemplate { get; set; } = null!;
}
