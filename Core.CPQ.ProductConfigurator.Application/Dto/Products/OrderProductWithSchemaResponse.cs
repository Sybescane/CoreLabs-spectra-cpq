using System.Text.Json;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;
using Core.CPQ.ProductConfigurator.Contract.Dto.Products;
using Core.CPQ.ProductConfigurator.Application.Dto.ProductTemplates;

namespace Core.CPQ.ProductConfigurator.Application.Dto.Products;

public record OrderProductWithSchemaResponse
{
    public Guid Id { get; set; }
    
    /// <summary>
    /// Количество товаров
    /// </summary>
    public int Quantity { get; set; } = 0;
    
    public required PriceCalcResult Price { get;set; }
    public required ProductTemplateResponse Template { get; set; }
    
    public List<RelatedOrderProductResponse> RelatedProducts { get; set; } = [];

    public List<FieldDataResponse> Data { get; set; } = [];
}

public record RelatedOrderProductResponse
{
    /// <summary>
    /// ID правила, по которому создан продукт
    /// </summary>
    public Guid RuleId { get; init; }

    /// <summary>
    /// Шаблон зависимого продукта
    /// </summary>
    public ProductTemplateResponse Template { get; init; } = null!;

    /// <summary>
    /// Вычисленное количество
    /// </summary>
    public int Quantity { get; init; }

    /// <summary>
    /// Результат расчёта цены
    /// </summary>
    public PriceCalcResult Price { get; init; } = null!;
}
