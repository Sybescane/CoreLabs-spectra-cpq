using Core.CPQ.Auth.Contract.Dto;
using Core.CPQ.Auth.Contract.Dto.Auth;
using Core.CPQ.Auth.Contract.Services;
using Core.CPQ.Framework.Api.Errors;
using Core.CPQ.Framework.Auth.Abstractions;
using Core.CPQ.Framework.Results;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.Auth.Api.Controllers.Auth;

[ApiController]
[Route("api/v1/auth")]
public class AuthController(
    ICurrentUserAccessor currentUserAccessor,
    IAuthService authService) : ControllerBase
{
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] AuthUserDto dto, CancellationToken ct)
    {
        dto.UserAgent ??= Request.Headers.UserAgent.ToString();
        dto.IpAddress ??= HttpContext.Connection.RemoteIpAddress?.ToString();

        var result = await authService.LoginAsync(dto, ct);
        return result switch
        {
            LoginResponse response => Ok(response),
            IErrorResult error => this.ToProblem(error),
            _ => this.ToEmptyResultProblem()
        };
    }

    [HttpPost("select-membership")]
    public async Task<IActionResult> SelectMembership(
        [FromBody] SelectMembershipRequest request,
        CancellationToken ct)
    {
        request.UserAgent ??= Request.Headers.UserAgent.ToString();
        request.IpAddress ??= HttpContext.Connection.RemoteIpAddress?.ToString();

        var result = await authService.SelectMembershipAsync(request, ct);
        return result switch
        {
            TokenPairDto tokens => Ok(tokens),
            IErrorResult error => this.ToProblem(error),
            _ => this.ToEmptyResultProblem()
        };
    }

    [HttpPost("refresh")]
    public async Task<IActionResult> RefreshToken([FromBody] RefreshTokenRequest refreshToken, CancellationToken ct)
    {
        var result = await authService.RefreshTokenAsync(refreshToken, ct);
        return result switch
        {
            string accessToken => Ok(new { accessToken }),
            IErrorResult error => this.ToProblem(error),
            _ => this.ToEmptyResultProblem()
        };
    }

    [HttpDelete("logout")]
    [Authorize(Policy = "AccessTokenPolicy")]
    public async Task<IActionResult> Logout(CancellationToken ct)
    {
        try
        {
            var accountId = currentUserAccessor.AccountId
                            ?? throw new UnauthorizedAccessException("Account ID not found in token.");
            await authService.Logout(accountId, ct);
            return NoContent();
        }
        catch (Exception e)
        {
            Console.WriteLine(e);
            throw;
        }
    }
}
