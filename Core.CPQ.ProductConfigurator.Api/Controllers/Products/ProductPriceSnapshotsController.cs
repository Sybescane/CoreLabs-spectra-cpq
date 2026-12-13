using Core.CPQ.Framework.Api.Context;
using Core.CPQ.ProductConfigurator.Application.Services.ProductPriceSnapshots;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductPriceSnapshots;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.ProductConfigurator.Api.Controllers.Products;

[ApiController]
[Authorize]
[Route("/api/v1/products/{productId:guid}/price-snapshots")]
public sealed class ProductPriceSnapshotsController(
    IProductPriceSnapshotService service,
    IRequestContextFactory contextFactory)
    : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetHistory(
        Guid productId,
        CancellationToken ct = default)
    {
        try
        {
            var history = await service.GetHistoryAsync(
                contextFactory.RequireCompanyContext(),
                productId,
                ct);
            return Ok(history);
        }
        catch (Exception e)
        {
            return BadRequest(new { errors = e.Message });
        }
    }

    [HttpGet("active")]
    public async Task<IActionResult> GetActive(
        Guid productId,
        CancellationToken ct = default)
    {
        try
        {
            var snapshot = await service.GetActiveAsync(
                contextFactory.RequireCompanyContext(),
                productId,
                ct);
            return Ok(snapshot);
        }
        catch (Exception e)
        {
            return BadRequest(new { errors = e.Message });
        }
    }

    [HttpPost("recalculate")]
    public async Task<IActionResult> Recalculate(
        Guid productId,
        CancellationToken ct = default)
    {
        try
        {
            var snapshot = await service.RecalculateAsync(
                contextFactory.RequireRequestContext(),
                productId,
                ct);
            return Ok(snapshot);
        }
        catch (Exception e)
        {
            return BadRequest(new { errors = e.Message });
        }
    }

    [HttpPost("manual")]
    public async Task<IActionResult> CreateManual(
        Guid productId,
        [FromBody] CreateManualPriceSnapshotRequest request,
        CancellationToken ct = default)
    {
        try
        {
            var snapshot = await service.CreateManualAsync(
                contextFactory.RequireRequestContext(),
                productId,
                request,
                ct);
            return Ok(snapshot);
        }
        catch (Exception e)
        {
            return BadRequest(new { errors = e.Message });
        }
    }
}
