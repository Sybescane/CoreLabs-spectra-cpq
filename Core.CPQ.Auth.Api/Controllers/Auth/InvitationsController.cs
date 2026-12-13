using Core.CPQ.Auth.Contract.Dto.invitations;
using Core.CPQ.Auth.Contract.Services;
using Core.CPQ.Framework.Api.Context;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.Auth.Api.Controllers.Auth;

[ApiController]
[Route("api/v1/invitations")]
[Authorize]
public class InvitationsController : ControllerBase
{
    private readonly IInvitationService _invitationService;
    private readonly IRequestContextFactory _contextFactory;

    public InvitationsController(
        IInvitationService invitationService,
        IRequestContextFactory contextFactory)
    {
        _invitationService = invitationService;
        _contextFactory = contextFactory;
    }

    [HttpPost]
    public async Task<ActionResult<InvitationResponse>> CreateInvitation([FromBody] CreateInvitationRequest request, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _invitationService.CreateInvitationAsync(
                _contextFactory.RequireRequestContext(),
                request,
                cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpGet("validate")]
    [AllowAnonymous]
    public async Task<ActionResult<ValidateInvitationResponse>> ValidateToken([FromQuery] string token)
    {
        try
        {
            var result = await _invitationService.ValidateTokenAsync(token);
            return Ok(result);
        }
        catch (Exception)
        {
            return Ok(new ValidateInvitationResponse { IsValid = false });
        }
    }

    [HttpGet]
    public async Task<ActionResult<List<InvitationResponse>>> GetInvitations()
    {
        try
        {
            var result = await _invitationService.GetInvitationsAsync(
                _contextFactory.RequireCompanyContext());
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpDelete("{id:guid}")]
    public async Task<ActionResult> RevokeInvitation(Guid id)
    {
        try
        {
            await _invitationService.RevokeInvitationAsync(
                _contextFactory.RequireCompanyContext(),
                id);
            return Ok(new { Message = "Приглашение успешно отменено" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpPost("{id:guid}/resend")]
    public async Task<ActionResult<InvitationResponse>> ResendInvitation(Guid id, CancellationToken cancellationToken)
    {
        try
        {
            var result = await _invitationService.ResendInvitationAsync(
                _contextFactory.RequireCompanyContext(),
                id,
                cancellationToken);
            return Ok(result);
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }

    [HttpPost("accept")]
    [AllowAnonymous]
    public async Task<ActionResult> AcceptInvitation([FromBody] AcceptInvitationRequest request, CancellationToken cancellationToken)
    {
        try
        {
            await _invitationService.AcceptInvitationAsync(request, cancellationToken);
            return Ok(new { Message = "Пользователь успешно зарегистрирован" });
        }
        catch (Exception ex)
        {
            return BadRequest(new { Message = ex.Message });
        }
    }
}
