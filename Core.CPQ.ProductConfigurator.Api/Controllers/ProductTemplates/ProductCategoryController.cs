using Core.CPQ.Framework.Api.Context;
using CoreLabs.Cqrs;
using Core.CPQ.ProductConfigurator.Contract.Commands.ProductCategories;
using Core.CPQ.ProductConfigurator.Contract.Dto.ProductCategories;
using Core.CPQ.ProductConfigurator.Contract.Queries.ProductCategories;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Core.CPQ.ProductConfigurator.Api.Controllers.ProductTemplates;

[ApiController]
[Authorize]
[Route("/api/v1/product-templates/categories")]
public class ProductCategoryController(
    IDispatcher dispatcher,
    IRequestContextFactory contextFactory) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetCategoryTree(CancellationToken cancellationToken)
    {
        var tree = await dispatcher.Query(
            new GetProductCategoryTreeQuery(contextFactory.RequireCompanyContext()),
            cancellationToken);
        return Ok(tree);
    }

    [HttpPost]
    public async Task<IActionResult> CreateCategory([FromBody] CreateCategoryDto dto, CancellationToken cancellationToken)
    {
        try
        {
            var id = await dispatcher.Send(
                new CreateProductCategoryCommand(
                    contextFactory.RequireCompanyContext(),
                    dto.Name,
                    dto.ParentId),
                cancellationToken);
            return Created($"/api/v1/product-templates/categories/{id}", new { id });
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpPut("{id:guid}/name")]
    public async Task<IActionResult> UpdateCategoryName(
        Guid id,
        [FromBody] ProductCategoryDto dto,
        CancellationToken cancellationToken)
    {
        try
        {
            await dispatcher.Send(
                new UpdateProductCategoryCommand(
                    contextFactory.RequireCompanyContext(),
                    dto.Id,
                    dto.ParentCategoryId,
                    dto.CategoryName),
                cancellationToken);
            return NoContent();
        }
        catch (InvalidDataException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (Exception ex)
        {
            return BadRequest(ex.Message);
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<IActionResult> DeleteCategory(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            await dispatcher.Send(new DeleteProductCategoryCommand(
                contextFactory.RequireCompanyContext(),
                id), cancellationToken);
            return NoContent();
        }
        catch (InvalidOperationException ex)
        {
            return BadRequest(ex.Message);
        }
        catch (DbUpdateException ex)
        {
            return Conflict(new
            {
                message = "Нельзя удалить категорию, к которой привязаны связанные данные. Удалите или перенесите связанные элементы."
            });
        }
        catch (Exception)
        {
            return StatusCode(500, new
            {
                message = "Не удалось удалить категорию. Попробуйте позже."
            });
        }
    }
}
