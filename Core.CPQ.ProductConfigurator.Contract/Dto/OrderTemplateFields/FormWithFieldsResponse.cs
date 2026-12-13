namespace Core.CPQ.ProductConfigurator.Contract.Dto.OrderTemplateFields;

public class FormWithFieldsResponse
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public int Order { get; set; }
    public List<FieldResponse> Fields { get; set; } = [];
}
