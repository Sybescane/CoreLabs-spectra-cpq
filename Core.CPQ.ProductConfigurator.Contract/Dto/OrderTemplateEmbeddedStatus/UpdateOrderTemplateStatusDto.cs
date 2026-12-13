namespace Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateEmbeddedStatus;

public class UpdateOrderTemplateStatusDto
{
    public required string Name { get; set; }
    public required string Color { get; set; }
    public required bool IsStarted { get; set; }
    public required bool IsFinal  { get; set; }
    
}