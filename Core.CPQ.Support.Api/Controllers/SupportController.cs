using CoreLabs.Cqrs;
using Core.CPQ.Framework.Api.Context;
using Core.CPQ.Support.Contract.Commands;
using Core.CPQ.Support.Api.Dto;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.Support.Api.Controllers;

[ApiController]
[Authorize]
[Route("api/v1/support")]
public class SupportController(
    IDispatcher dispatcher,
    IRequestContextFactory contextFactory) : ControllerBase
{
    [HttpPost]
    public async Task<ActionResult<Guid>> Create(
        [FromForm] CreateSupportRequest form,
        CancellationToken ct)
    {
        var files = new List<FileUploadDto>();

        foreach (var f in form.Files)
        {
            await using var ms = new MemoryStream();
            await f.CopyToAsync(ms, ct);
            ms.Position = 0;

            files.Add(new FileUploadDto
            {
                FileName = Path.GetFileName(f.FileName),
                ContentType = f.ContentType,
                Stream = new MemoryStream(ms.ToArray())
            });
        }

        var command = new CreateSupportRequestCommand
        {
            Context = contextFactory.RequireRequestContext(),
            Comment = form.Comment,
            IsContactAllowed = form.IsContactAllowed,
            Files = files
        };

        var id = await dispatcher.Send(command, ct);

        return Ok(id);
    }
}
