using System.ComponentModel.DataAnnotations;
using Core.CPQ.Auth.Contract.Dto;
using Core.CPQ.Auth.Contract.Services;
using Core.CPQ.Company.API.Host.Authorization;
using Core.CPQ.Company.API.Host.Context;
using Core.CPQ.Company.Contract.Dto;
using Core.CPQ.Company.Contract.Interfaces;
using Core.CPQ.Framework.Api.Errors;
using Core.CPQ.Framework.Results;
using Microsoft.AspNetCore.Mvc;

namespace Core.CPQ.Company.API.Host.Endpoints;

public static class CompanyApiEndpoints
{
    public const string CompaniesRoute = "/api/v1/companies";
    public const string SystemFeaturesRoute = "/api/v1/system-features";
    public const string AuthRoute = "/api/v1/auth";
    public const string ProfileRoute = "/api/v1/me";

    extension(IEndpointRouteBuilder endpoints)
    {
        public IEndpointRouteBuilder MapCompanyApiEndpoints()
        {
            endpoints.MapCompanyManagementEndpoints();
            endpoints.MapSystemFeatureEndpoints();
            endpoints.MapPlatformAuthEndpoints();
            endpoints.MapPlatformProfileEndpoints();

            return endpoints;
        }

        private void MapCompanyManagementEndpoints()
        {
            var group = endpoints.MapGroup(CompaniesRoute)
                .RequireAuthorization(CpqAuthorizationPolicies.PlatformAdmin)
                .WithTags("Companies");

            group.MapGet("", GetCompanies);
            group.MapPost("", CreateCompany);
            group.MapPost("/{companyId:guid}/admins/invitations", InviteCompanyAdmin);
            group.MapPut("/{companyId:guid}/features", UpdateSystemFeatures);
            group.MapPut("/{companyId:guid}", ReplaceCompany);
            group.MapDelete("/{companyId:guid}", DeleteCompany);
        }

        private void MapSystemFeatureEndpoints()
        {
            endpoints.MapGroup(SystemFeaturesRoute)
                .RequireAuthorization(CpqAuthorizationPolicies.PlatformAdmin)
                .WithTags("System Features")
                .MapGet("", (ISystemFeatureService systemFeatureService) =>
                    Results.Ok(systemFeatureService.GetAll()));
        }

        private void MapPlatformAuthEndpoints()
        {
            var group = endpoints.MapGroup(AuthRoute)
                .WithTags("Platform Auth");

            group.MapPost("/login", Login).AllowAnonymous();
            group.MapPost("/refresh", RefreshToken).AllowAnonymous();
            group.MapDelete("/logout", Logout)
                .RequireAuthorization(CpqAuthorizationPolicies.PlatformAdmin);
        }

        private void MapPlatformProfileEndpoints()
        {
            endpoints.MapGet(ProfileRoute, Me)
                .WithTags("Platform Profile")
                .RequireAuthorization(CpqAuthorizationPolicies.PlatformAdmin);
        }
    }

    private static async Task<IResult> GetCompanies(
        ICompanyServices companyService,
        [FromQuery] int numberPage = 1,
        [FromQuery] int sizePage = 10,
        CancellationToken cancellationToken = default)
    {
        try
        {
            var result = await companyService.GetByPagedAsync(numberPage, sizePage, cancellationToken);
            return Results.Ok(result);
        }
        catch (Exception ex)
        {
            return Error(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    private static async Task<IResult> CreateCompany(
        [FromBody] CreateCompanyDto dto,
        ICompanyServices companyService,
        IPlatformAdminContextFactory contextFactory,
        CancellationToken ct)
    {
        try
        {
            var companyId = await companyService.CreateCompanyAsync(
                contextFactory.RequireActorContext(),
                dto,
                ct);

            return Results.Ok(new { id = companyId });
        }
        catch (ValidationException ex)
        {
            return Results.BadRequest(new { message = ex.Message });
        }
        catch (InvalidDataException ex)
        {
            return Results.Conflict(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return Error(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    private static async Task<IResult> UpdateSystemFeatures(
        Guid companyId,
        [FromBody] string[] features,
        ICompanyServices companyService,
        IPlatformAdminContextFactory contextFactory,
        CancellationToken ct)
    {
        try
        {
            await companyService.UpdateSystemFeatures(
                contextFactory.RequireActorContext(),
                companyId,
                features,
                ct);

            return Results.NoContent();
        }
        catch (ValidationException ex)
        {
            return Results.BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return Error(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    private static async Task<IResult> InviteCompanyAdmin(
        Guid companyId,
        [FromBody] InviteCompanyAdminRequest request,
        ICompanyServices companyService,
        IPlatformAdminContextFactory contextFactory,
        CancellationToken ct)
    {
        try
        {
            var invitation = await companyService.InviteCompanyAdminAsync(
                contextFactory.RequireActorContext(),
                companyId,
                request,
                ct);

            return Results.Ok(invitation);
        }
        catch (ValidationException ex)
        {
            return Results.BadRequest(new { message = ex.Message });
        }
        catch (InvalidDataException ex)
        {
            return Results.Conflict(new { message = ex.Message });
        }
        catch (InvalidOperationException ex)
        {
            return Results.BadRequest(new { message = ex.Message });
        }
        catch (ArgumentException ex)
        {
            return Results.NotFound(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return Error(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }
    
    private static async Task<IResult> ReplaceCompany(
        Guid companyId,
        [FromBody] CompanyUpdateRequest request,
        ICompanyServices companyService,
        IPlatformAdminContextFactory contextFactory,
        CancellationToken ct)
    {
        try
        {
            await companyService.ReplaceCompanyAsync(
                contextFactory.RequireActorContext(),
                companyId,
                request,
                ct);

            return Results.NoContent();
        }
        catch (ValidationException ex)
        {
            return Results.BadRequest(new { message = ex.Message });
        }
        catch (InvalidDataException ex)
        {
            return Results.BadRequest(new { message = ex.Message });
        }
        catch (Exception ex)
        {
            return Error(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    private static async Task<IResult> DeleteCompany(
        Guid companyId,
        ICompanyServices companyService,
        IPlatformAdminContextFactory contextFactory,
        CancellationToken ct)
    {
        try
        {
            await companyService.DeleteCompanyAsync(
                contextFactory.RequireActorContext(),
                companyId,
                ct);

            return Results.NoContent();
        }
        catch (Exception ex)
        {
            return Error(StatusCodes.Status500InternalServerError, ex.Message);
        }
    }

    private static async Task<IResult> Login(
        [FromBody] AuthUserDto dto,
        HttpContext httpContext,
        IAuthService authService,
        CancellationToken ct)
    {
        dto.UserAgent ??= httpContext.Request.Headers.UserAgent.ToString();
        dto.IpAddress ??= httpContext.Connection.RemoteIpAddress?.ToString();

        var result = await authService.LoginPlatformAdminAsync(dto, ct);
        return result switch
        {
            TokenPairDto tokens => Results.Ok(tokens),
            IErrorResult error => ToProblem(error, httpContext),
            _ => ToProblem(EmptyResultError, httpContext)
        };
    }

    private static async Task<IResult> RefreshToken(
        [FromBody] RefreshTokenRequest refreshToken,
        HttpContext httpContext,
        IAuthService authService,
        CancellationToken ct)
    {
        var result = await authService.RefreshPlatformAdminTokenAsync(refreshToken, ct);
        return result switch
        {
            string accessToken => Results.Ok(new { accessToken }),
            IErrorResult error => ToProblem(error, httpContext),
            _ => ToProblem(EmptyResultError, httpContext)
        };
    }

    private static async Task<IResult> Logout(
        IAuthService authService,
        ICurrentPlatformAdminAccessor currentPlatformAdmin,
        CancellationToken ct)
    {
        var accountId = currentPlatformAdmin.AccountId
                     ?? throw new UnauthorizedAccessException("Account ID not found in token.");

        await authService.Logout(accountId, ct);
        return Results.NoContent();
    }

    private static IResult Me(ICurrentPlatformAdminAccessor currentPlatformAdmin)
    {
        var accountId = currentPlatformAdmin.AccountId
                     ?? throw new UnauthorizedAccessException("Account ID not found in token.");

        return Results.Ok(new
        {
            accountId,
            fio = currentPlatformAdmin.Fio,
            email = currentPlatformAdmin.Email,
            isSuperAdmin = true,
            role = new
            {
                id = "platform-admin",
                name = "Platform Admin",
                permissions = currentPlatformAdmin.PlatformPermissions
                    .Select(x => new { id = x, name = x })
                    .ToArray()
            },
            department = new
            {
                id = "platform",
                name = "Platform"
            },
            company = new
            {
                id = "platform",
                name = "Platform",
                systemFeatures = Array.Empty<object>()
            }
        });
    }

    private static IResult Error(int statusCode, string message)
    {
        return Results.Json(new { message }, statusCode: statusCode);
    }

    private static Error EmptyResultError => new(
        "result.empty",
        "Операция вернула пустой результат.",
        ErrorType.Conflict);

    private static IResult ToProblem(IErrorResult error, HttpContext httpContext)
    {
        var problemDetails = ErrorProblemDetailsMapper.ToProblemDetails(error, httpContext);
        return Results.Problem(problemDetails);
    }
}
