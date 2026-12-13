namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class OrderFormFieldEntity : FieldDefinitionEntity
{
    public Guid FormId { get; set; }

    public OrderFormEntity Form { get; set; } = null!;
}
