using System.ComponentModel.DataAnnotations;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductTemplates;
using Core.CPQ.ProductConfigurator.Contract.Services.ProductTemplates;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.ProductConfigurator.Api.Controllers.ProductTemplates;

[ApiController]
[Authorize]
[Route("api/v1/product-templates/{templateId:guid}/dependency-rules")]
public class ProductTemplateDependencyController(
    IProductTemplateDependencyService dependencyService,
    ILogger<ProductTemplateDependencyController> logger)
    : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<List<ProductDependencyRuleResponse>>> GetRules(
        [FromRoute] Guid templateId,
        CancellationToken ct)
    {
        try
        {
            var result = await dependencyService.GetRulesAsync(templateId, ct);
            return Ok(result);
        }
        catch (NotFoundException e)
        {
            logger.LogWarning(e, "Template {TemplateId} not found", templateId);
            return NotFound("Шаблон продукта не найден.");
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error getting dependency rules for template {TemplateId}", templateId);
            return StatusCode(500, "Ошибка получения правил зависимостей.");
        }
    }
    
    [HttpPost]
    public async Task<ActionResult<ProductDependencyRuleResponse>> AddRule(
        [FromRoute] Guid templateId,
        [FromBody] CreateProductDependencyRuleRequest request,
        CancellationToken ct)
    {
        if (request is null)
            return BadRequest("Тело запроса не может быть пустым.");

        try
        {
            var result = await dependencyService.AddRuleAsync(templateId, request, ct);

            return CreatedAtAction(
                nameof(GetRules),
                new { templateId },
                result);
        }
        catch (ValidationException e)
        {
            logger.LogWarning(e, "Validation error adding dependency rule to template {TemplateId}", templateId);
            return BadRequest(e.Message);
        }
        catch (NotFoundException e)
        {
            logger.LogWarning(e, "Template {TemplateId} not found", templateId);
            return NotFound("Шаблон продукта не найден.");
        }
        catch (Exception e)
        {
            logger.LogError(e, "Error adding dependency rule to template {TemplateId}", templateId);
            return StatusCode(500, "Ошибка добавления правила зависимости.");
        }
    }
    
    [HttpDelete("{ruleId:guid}")]
    public async Task<IActionResult> DeleteRule(
        [FromRoute] Guid templateId,
        [FromRoute] Guid ruleId,
        CancellationToken ct)
    {
        try
        {
            await dependencyService.DeleteRuleAsync(templateId, ruleId, ct);
            return NoContent();
        }
        catch (NotFoundException e)
        {
            logger.LogWarning(e, "Template {TemplateId} not found", templateId);
            return NotFound("Шаблон продукта не найден.");
        }
        catch (Exception e)
        {
            logger.LogError(e,
                "Error deleting dependency rule {RuleId} for template {TemplateId}",
                ruleId, templateId);

            return StatusCode(500, "Ошибка удаления правила зависимости.");
        }
    }
}
