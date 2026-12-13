namespace Core.CPQ.ProductConfigurator.Contract.Dto.Orders;

public record OrderInfoResponse
{
    public required Guid Id { get; set; }
    public required int Number { get; set; }
    public required Guid TemplateId { get; set; }
    public required string TemplateName { get; set; }
    public required DateTime Created { get; set; }
    public required DateTime Updated { get; set; }
    public required OrderStatusResponse Status { get; set; }
    public required List<OrderFormDataResponse> OrderData { get; set; }
}

public record OrderStatusResponse
{
    public required Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Color { get; set; } = null!;
    public bool IsStarted { get; set; }
    public bool IsFinal { get; set; }
    public List<Guid> Transitions { get; set; } = [];
}

public record OrderFormDataResponse
{
    public required Guid FormId { get; set; }
    public required string FormName { get; set; }
    public List<FieldDataResponse> Fields { get; set; } = [];
}

public record FieldDataResponse
{
    public required Guid FieldId { get; set; }
    public object? Value { get; set; }
}