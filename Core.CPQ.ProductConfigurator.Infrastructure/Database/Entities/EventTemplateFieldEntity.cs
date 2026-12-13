namespace Core.CPQ.ProductConfigurator.Infrastructure.Database.Entities;

public class EventTemplateFieldEntity : FieldDefinitionEntity
{
    public Guid EventTemplateId { get; set; }

    public EventTemplateEntity EventTemplate { get; set; } = null!;
}
