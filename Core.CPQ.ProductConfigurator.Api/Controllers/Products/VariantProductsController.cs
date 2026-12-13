using Core.CPQ.Framework.Api.Context;
using Core.CPQ.ProductConfigurator.Application.Services.Products;
using Core.CPQ.ProductConfigurator.Contract.Dto.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Core.CPQ.ProductConfigurator.Api.Controllers.Products;

[ApiController]
[Authorize]
[Route("/api/v1/orders/{orderId:guid}/variants/{variantId:guid}/products")]
public class VariantProductsController(
    IProductService productService,
    IRequestContextFactory contextFactory)
    : ControllerBase
{
    [HttpPost]
    [SwaggerOperation(
        Summary = "Добавление продукта в вариант заказа",
        Description = "Создает продукт внутри конкретного варианта"
    )]
    public async Task<IActionResult> AddProduct(
        Guid orderId,
        Guid variantId,
        [FromBody] AddProductRequest request,
        CancellationToken ct)
    {
        var productId = await productService.AddProduct(
            contextFactory.RequireRequestContext(),
            orderId,
            variantId,
            request,
            ct);

        return Ok(productId);
    }

    [HttpDelete("{productId:guid}")]
    [SwaggerOperation(
        Summary = "Удаление продукта из варианта"
    )]
    public async Task<IActionResult> RemoveProduct(
        Guid orderId,
        Guid variantId,
        Guid productId,
        CancellationToken ct)
    {
        await productService.RemoveProduct(
            contextFactory.RequireCompanyContext(),
            orderId,
            variantId,
            productId,
            ct);

        return Ok(productId);
    }

    [HttpGet]
    [SwaggerOperation(
        Summary = "Получить продукты конкретного варианта"
    )]
    public async Task<IActionResult> GetProducts(
        Guid orderId,
        Guid variantId,
        CancellationToken ct)
    {
        var products = await productService
            .GetProductsByVariantId(
                contextFactory.RequireCompanyContext(),
                orderId,
                variantId,
                ct);

        return Ok(products);
    }
}
