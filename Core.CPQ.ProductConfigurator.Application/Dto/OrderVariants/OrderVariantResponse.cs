using Core.CPQ.ProductConfigurator.Application.Dto.Products;
using Core.CPQ.ProductConfigurator.Contract.Dto.Products;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;

namespace Core.CPQ.ProductConfigurator.Application.Dto.OrderVariants;

public class OrderVariantResponse
{
    public required Guid Id { get; set; }
    public bool IsPriority { get; set; }

    public List<OrderProductWithSchemaResponse> Products { get; set; } = [];

    public double TotalAmount { get; set; }
}
