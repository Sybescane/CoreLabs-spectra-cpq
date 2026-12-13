using Core.CPQ.Framework.Api.Errors;
using Core.CPQ.Framework.Results;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;
using Core.CPQ.ProductConfigurator.Contract.Services.ProductTemplates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.ProductConfigurator.Api.Controllers.ProductTemplates;

[ApiController]
[Authorize]
[Route("/api/v1/product-templates")]
public class ProductTemplatePricingController(IProductPricingService productPricingService) : ControllerBase
{
    [HttpPut("{templateId:guid}/pricing")]
    public async Task<IActionResult> UpdatePricing(
        Guid templateId,
        [FromBody] UpdateProductPricingRequest dto,
        CancellationToken ct)
    {
        var result = await productPricingService.UpdatePricingAsync(templateId, dto, ct);
        return result switch
        {
            Success => Ok(),
            IErrorResult error => this.ToProblem(error),
            _ => this.ToEmptyResultProblem()
        };
    }

    [HttpGet("{templateId:guid}/pricing/variables")]
    public async Task<ActionResult<List<PricingVariableDto>>> GetPricingVariables(
        Guid templateId,
        CancellationToken ct)
    {
        var vars = await productPricingService.GetPricingVariables(templateId, ct);
        return Ok(vars);
    }
}
