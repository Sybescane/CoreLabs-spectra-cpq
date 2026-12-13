using System.Text.Json;
using Core.CPQ.Framework.Api.Context;
using Core.CPQ.ProductConfigurator.Application.Services.Products;
using Core.CPQ.ProductConfigurator.Contract.Dto.Products;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.ProductConfigurator.Api.Controllers.Products;

[ApiController]
[Authorize]
[Route("/api/v1/products/{productId:guid}")]
public class ProductController(
    IProductService productService,
    IRequestContextFactory contextFactory) : ControllerBase
{
    [HttpPut("fields/{fieldKey:guid}")]
    public async Task<IActionResult> UpdateField(Guid productId, Guid fieldKey, [FromBody] JsonElement value,
        CancellationToken ct = default)
    {
        await productService.UpdateField(
            contextFactory.RequireRequestContext(),
            productId,
            fieldKey,
            value,
            ct);
        return Ok();
    }

    [HttpPatch("quantity")]
    public async Task<IActionResult> UpdateQuantity(
        Guid productId,
        [FromBody] UpdateProductQuantityRequest request,
        CancellationToken ct = default)
    {
        await productService.UpdateQuantity(
            contextFactory.RequireRequestContext(),
            productId,
            request.Quantity,
            ct);
        return Ok();
    }

    [HttpGet]
    public async Task<IActionResult> GetById(Guid productId, CancellationToken ct = default)
    {
        var product = await productService.GetProductById(
            contextFactory.RequireCompanyContext(),
            productId,
            ct);
        return Ok(product);
    }
}
