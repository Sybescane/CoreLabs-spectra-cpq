namespace Core.CPQ.ProductConfigurator.Application.Services.CommercialOffers.Models;

public sealed record CommercialOfferDocumentModel
{
    public required string OfferNumber { get; init; }
    public required string CreatedAt { get; init; }
    public required CompanyBlock Company { get; init; }
    public required OrderBlock Order { get; init; }
    public IReadOnlyCollection<ProductBlock> Products { get; init; } = [];
    public double TotalPrice { get; init; }
    public string Currency { get; init; } = "RUB";
    public string SystemName { get; init; } = "CPQ";
}

public sealed record CompanyBlock
{
    public required string Name { get; init; }
    public string? Inn { get; init; }
    public string? Address { get; init; }
}

public sealed record OrderBlock
{
    public required Guid OrderId { get; init; }
    public required string TemplateName { get; init; }
    public required string Status { get; init; }
    public IReadOnlyCollection<KeyValuePair<string, string>> Fields { get; init; } = [];
}

public sealed record ProductBlock
{
    public required string Name { get; init; }
    public int Quantity { get; init; }
    public double UnitPrice { get; init; }
    public double TotalPrice { get; init; }
    public IReadOnlyCollection<KeyValuePair<string, string>> Fields { get; init; } = [];
}
