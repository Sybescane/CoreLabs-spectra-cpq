using Microsoft.AspNetCore.Authorization;

namespace Core.CPQ.Framework.Api.Authorization;

public sealed record CompanyPermissionRequirement(string PermissionId) : IAuthorizationRequirement;
