namespace Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateEmbeddedStatus;

public record CreateOrderTemplateStatusDto
{
    public required string Name { get; set; }
    public required string Color { get; set; }
    public bool IsStarted {get; set;}
    public bool IsFinal { get; set; }
}
