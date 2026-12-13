using Core.CPQ.ProductConfigurator.Application.Dto.Products;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;
using Core.CPQ.ProductConfigurator.Contract.Dto.Products;
using Core.CPQ.ProductConfigurator.Domain.Products.Calculation;
using Core.CPQ.ProductConfigurator.Application.Services.ProductTemplates;

namespace Core.CPQ.ProductConfigurator.Application.Services.Products;

internal static class ProductCalculationResultMapper
{
    public static OrderProductWithSchemaResponse ToResponse(ProductCalculationResult result)
    {
        return new OrderProductWithSchemaResponse
        {
            Id = result.Product.Id,
            Quantity = result.Product.Quantity,
            Template = ProductTemplateResponseMapper.ToResponse(result.Template),
            Price = result.Price.ToResponse(),
            Data = result.Template.Fields
                .Select(field =>
                {
                    var fieldValue = result.FieldValues
                        .FirstOrDefault(x => x.FieldId == field.Id);

                    return new FieldDataResponse
                    {
                        FieldId = field.Id,
                        Value = fieldValue?.GetValue()
                    };
                })
                .ToList(),
            RelatedProducts = result.RelatedProducts
                .Select(ToResponse)
                .ToList()
        };
    }

    private static RelatedOrderProductResponse ToResponse(RelatedProductCalculationResult result)
    {
        return new RelatedOrderProductResponse
        {
            RuleId = result.RuleId,
            Template = ProductTemplateResponseMapper.ToResponse(result.Template),
            Quantity = result.Quantity,
            Price = result.Price.ToResponse()
        };
    }
}
