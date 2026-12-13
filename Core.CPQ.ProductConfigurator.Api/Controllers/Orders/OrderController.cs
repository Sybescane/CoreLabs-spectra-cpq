using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Core.CPQ.Framework.Api.Context;
using Core.CPQ.Framework.Common.Exceptions;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Contract.Commands.Orders;
using Core.CPQ.ProductConfigurator.Contract.Dto.Orders;
using Core.CPQ.ProductConfigurator.Contract.Queries.Orders;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Swashbuckle.AspNetCore.Annotations;

namespace Core.CPQ.ProductConfigurator.Api.Controllers.Orders;

[ApiController]
[Authorize]
[Route("/api/v1/orders")]
public class OrderController(
    IDispatcher dispatcher,
    IRequestContextFactory contextFactory) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetAll(CancellationToken cancellationToken)
    {
        try
        {
            var data =  await dispatcher.Query(
                new GetOrdersQuery(contextFactory.RequireCompanyContext()),
                cancellationToken);
            return Ok(data);
        }
        catch (Exception e)
        {
            return StatusCode(500, new {errors = e.Message});
        }
       
    }

    [HttpGet("{id:guid}")]
    public async Task<IActionResult> GetById(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var data =  await dispatcher.Query(
                new GetOrderQuery(contextFactory.RequireCompanyContext(), id),
                cancellationToken);
            return Ok(data);
        }
        catch (Exception e)
        {
            return StatusCode(500, new {errors = e.Message});
        }
    }

    [HttpPost]
    [SwaggerOperation(
        Summary = "Создание заказа",
        Description = "Создается заказ на основе шаблона"
    )]
    public async Task<IActionResult> Create([FromBody] CreateOrderRequest orderRequest)
    {
        try
        {
            var orderId = await dispatcher.Send(
                new CreateOrderCommand(contextFactory.RequireRequestContext(), orderRequest));
            return Ok(orderId);
        }
        
        catch (Exception e)
        {
            return StatusCode(500, new {errors = e.Message});
        }
    }
    

    [HttpPut("{orderId:guid}/fields/{fieldId}")]
    [SwaggerOperation(
        Summary = "Обновить поле заказа"
    )]
    public async Task<IActionResult> UpdateField(Guid orderId, Guid fieldId, [FromBody] JsonElement value, CancellationToken ct = default)
    {
        try
        {
            await dispatcher.Send(
                new UpdateOrderFieldCommand(
                    contextFactory.RequireCompanyContext(),
                    orderId,
                    fieldId,
                    value),
                ct);
            return Ok();
        }
        catch (Exception e)
        {
            return StatusCode(500, new {errors = e.Message});
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteOrder(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await dispatcher.Send(
                new DeleteOrderCommand(contextFactory.RequireCompanyContext(), id),
                cancellationToken);
            return Ok();
        }
        catch (Exception e)
        {
            return StatusCode(500, new {errors = e.Message});
        }
    }

    // [HttpPost("{id}/clone")]
    // public async Task<IActionResult> CloneOrder(string id, CancellationToken cancellationToken)
    // {
    //     try
    //     {
    //         var cloneOrderId = await orderService.CloneOrder(id, cancellationToken);
    //         return Ok(cloneOrderId);
    //     }
    //     catch (NotFoundException ex)
    //     {
    //         return BadRequest(ex.Message);
    //     }
    //     catch (ForbiddenAccessException ex)
    //     {
    //         return BadRequest(ex.Message);
    //     }
    //     catch (Exception ex)
    //     {
    //         return StatusCode(500, new {errors = ex.Message});
    //     }
    // }

    [HttpGet("{orderId:guid}/status/transitions")]
    public async Task<IActionResult> GetTransitions(Guid orderId, CancellationToken cancellationToken)
    {
        try
        {
            var statuses = await dispatcher.Query(
                new GetAvailableOrderStatusTransitionsQuery(
                    contextFactory.RequireCompanyContext(),
                    orderId),
                cancellationToken);
            return Ok(statuses);
        }
        catch (NotFoundException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new {errors = ex.Message});
        }
    }
    
    [HttpPatch("{orderId:guid}/status")]
    public async Task<IActionResult> UpdateOrderStatus(
        Guid orderId,
        [FromBody] UpdateOrderStatusRequest request,
        CancellationToken ct)
    {
        try
        {
            await dispatcher.Send(
                new UpdateOrderStatusCommand(
                    contextFactory.RequireRequestContext(),
                    orderId,
                    request.TargetStatusId),
                ct);
            return Ok();
        }
        catch (NotFoundException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (ValidationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return StatusCode(500, new {errors = ex.Message});
        }
    }
    
}
