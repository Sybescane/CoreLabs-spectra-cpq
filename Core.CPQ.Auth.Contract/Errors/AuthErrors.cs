using Core.CPQ.Framework.Results;

namespace Core.CPQ.Auth.Contract.Errors;

public sealed record InvalidCredentialsError : IErrorResult
{
    public string Code => "auth.invalid_credentials";

    public string Message => "Invalid credentials or unauthorized access.";

    public ErrorType Type => ErrorType.Unauthorized;
}

public sealed record PlatformAdminCustomerLoginError : IErrorResult
{
    public string Code => "auth.platform_admin_customer_login";

    public string Message => "Platform administrator cannot sign in to the customer application.";

    public ErrorType Type => ErrorType.Unauthorized;
}

public sealed record CustomerPlatformAdminLoginError : IErrorResult
{
    public string Code => "auth.customer_platform_admin_login";

    public string Message => "Customer account cannot sign in to the platform administration.";

    public ErrorType Type => ErrorType.Unauthorized;
}

public sealed record NoActiveMembershipsError : IErrorResult
{
    public string Code => "auth.no_active_memberships";

    public string Message => "Account does not have active company memberships.";

    public ErrorType Type => ErrorType.Forbidden;
}

public sealed record InvalidMembershipSelectionTokenError : IErrorResult
{
    public string Code => "auth.invalid_membership_selection_token";

    public string Message => "Invalid membership selection token.";

    public ErrorType Type => ErrorType.Unauthorized;
}

public sealed record MembershipUnavailableError : IErrorResult
{
    public string Code => "auth.membership_unavailable";

    public string Message => "Membership is not available for this account.";

    public ErrorType Type => ErrorType.Forbidden;
}

public sealed record MembershipContextRequiredError : IErrorResult
{
    public string Code => "auth.membership_context_required";

    public string Message => "Membership context is required.";

    public ErrorType Type => ErrorType.Unauthorized;
}

public sealed record MembershipContextInvalidError : IErrorResult
{
    public string Code => "auth.membership_context_invalid";

    public string Message => "Membership context is invalid.";

    public ErrorType Type => ErrorType.Unauthorized;
}
