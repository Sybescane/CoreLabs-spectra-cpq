using Core.CPQ.Framework.Api.Context;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Application.Dto.OrderVariants;
using Core.CPQ.ProductConfigurator.Application.Queries.OrderVariants;
using Core.CPQ.ProductConfigurator.Contract.Commands.OrderVariants;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.ProductConfigurator.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/orders/{orderId:guid}/variants")]
public sealed class OrderVariantsController(
    IDispatcher dispatcher,
    IRequestContextFactory contextFactory
) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult> Create(
        [FromRoute] Guid orderId,
        CancellationToken ct)
    {
        var id = await dispatcher.Send(
            new CreateOrderVariantCommand(
                contextFactory.RequireCompanyContext(),
                orderId),
            ct);

        return Ok(new { Id = id });
    }
    
    [HttpPost("{variantId:guid}/copy")]
    public async Task<IActionResult> Copy(
        [FromRoute] Guid orderId,
        [FromRoute] Guid variantId,
        CancellationToken ct)
    {
        var newId = await dispatcher.Send(
            new CopyOrderVariantCommand(
                contextFactory.RequireRequestContext(),
                orderId,
                variantId),
            ct);

        return Ok(new { Id = newId });
    }

    [HttpDelete("{variantId:guid}")]
    public async Task<IActionResult> Delete(
        [FromRoute] Guid orderId,
        [FromRoute] Guid variantId,
        CancellationToken ct)
    {
        await dispatcher.Send(
            new DeleteOrderVariantCommand(
                contextFactory.RequireCompanyContext(),
                orderId,
                variantId),
            ct);
        return NoContent();
    }
    
    [HttpGet]
    public async Task<ActionResult<List<OrderVariantResponse>>> GetAll(
        [FromRoute] Guid orderId,
        CancellationToken ct)
    {
        var variants = await dispatcher.Query(
            new GetOrderVariantsByOrderQuery(
                contextFactory.RequireCompanyContext(),
                orderId),
            ct);
        return Ok(variants);
    }
    
    [HttpGet("{variantId:guid}")]
    public async Task<ActionResult<OrderVariantResponse>> Get(
        [FromRoute] Guid orderId,
        [FromRoute] Guid variantId,
        CancellationToken ct)
    {
        var variant = await dispatcher.Query(
            new GetOrderVariantQuery(
                contextFactory.RequireCompanyContext(),
                orderId,
                variantId),
            ct);
        return Ok(variant);
    }
    
    [HttpPost("{variantId:guid}/priority")]
    public async Task<IActionResult> SetPriority(
        [FromRoute] Guid orderId,
        [FromRoute] Guid variantId,
        CancellationToken ct)
    {
        await dispatcher.Send(
            new SetPriorityOrderVariantCommand(
                contextFactory.RequireCompanyContext(),
                orderId,
                variantId),
            ct);
        return NoContent();
    }
}
