// using Core.CPQ.ProductConfigurator.Contract.Dto.Products;
// using Core.CPQ.ProductConfigurator.Contract.Services;
// using Microsoft.AspNetCore.Authorization;
// using Microsoft.AspNetCore.Mvc;
// using Swashbuckle.AspNetCore.Annotations;
//
// namespace Core.CPQ.ProductConfigurator.Api.Controllers.Products;
//
// [ApiController]
// [Authorize]
// [Route("/api/v1/orders/{orderId}/products")]
// public class OrderProductsController(IProductService productService) : ControllerBase
// {
//     [HttpPost]
//     [SwaggerOperation(
//         Summary = "Добавление продукта в заказ",
//         Description = "Создает продукт на основе шаблона и значений по умолчанию"
//     )]
//     [Obsolete("Используйте POST /api/v1/orders/{orderId}/variants/{variantId}/products для добавления продукта в конкретный вариант заказа")]
//     public async Task<IActionResult> AddProduct(string orderId, [FromBody] AddProductRequest productRequest)
//     {
//         try
//         {
//             var productId = await productService.AddProduct(orderId, "", productRequest);
//             return Ok(productId);
//         }
//         catch (Exception e)
//         {
//             return BadRequest(new { errors = e.Message });
//         }
//     }
//     
//     [HttpDelete("{productId}")]
//     [SwaggerOperation(
//         Summary = "Удаление продукта из заказа"
//     )]
//     public async Task<IActionResult> RemoveProduct(string orderId, string productId, CancellationToken ct)
//     {
//         try
//         {
//             await productService.RemoveProduct(orderId, productId, ct);
//             return Ok(productId);
//         }
//         catch (Exception e)
//         {
//             return BadRequest(new { errors = e.Message });
//         }
//     }
//
//     [HttpGet]
//     [SwaggerOperation(
//         Summary = "Получить все продукты заказа"
//     )]
//     public async Task<IActionResult> GetProducts(string orderId, CancellationToken ct = default)
//     {
//         try
//         {
//             var products = await productService.GetProductsByOrderId(orderId, ct);
//             return Ok(products);
//         }
//         catch (Exception e)
//         {
//             return BadRequest(new { errors = e.Message });
//         }
//     }
// }
