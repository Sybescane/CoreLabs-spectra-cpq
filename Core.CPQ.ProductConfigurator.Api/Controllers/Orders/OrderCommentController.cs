using Core.CPQ.Framework.Api.Context;
using Core.CPQ.ProductConfigurator.Contract.Dto.OrderComment;
using Core.CPQ.ProductConfigurator.Contract.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.ProductConfigurator.Api.Controllers.Orders;

[ApiController]
[Authorize]
[Route("/api/v1/orders/{orderId:guid}/comments")]
public class OrderCommentsController(
    IOrderCommentService orderCommentService,
    IRequestContextFactory contextFactory) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> Get(
        Guid orderId,
        [FromQuery] DateTime? before,
        [FromQuery] int limit = 50,
        CancellationToken ct = default)
    {
        var result = await orderCommentService.GetByOrderAsync(
            contextFactory.RequireCompanyContext(),
            orderId,
            before,
            limit,
            ct);
        return Ok(result);
    }

    [HttpPost]
    public async Task<IActionResult> Create(
        Guid orderId,
        [FromBody] CreateOrderCommentRequest request,
        CancellationToken ct = default)
    {
        var dto = await orderCommentService.CreateAsync(
            contextFactory.RequireRequestContext(),
            orderId,
            request,
            ct);
        return Ok(dto);
    }

    [HttpDelete("{commentId:guid}")]
    public async Task<IActionResult> Delete(
        Guid orderId,
        Guid commentId,
        CancellationToken ct = default)
    {
        await orderCommentService.DeleteAsync(
            contextFactory.RequireRequestContext(),
            orderId,
            commentId,
            ct);
        return Ok();
    }
}
