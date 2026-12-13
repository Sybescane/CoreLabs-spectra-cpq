using Core.CPQ.Framework.Auth.Abstractions;
using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.Framework.Api.Context;

internal sealed class HttpRequestContextFactory(ICurrentUserAccessor currentUser)
    : IRequestContextFactory
{
    public RequestContext RequireRequestContext()
    {
        return new RequestContext(
            RequireCompanyContext(),
            RequireActorContext());
    }

    public CompanyContext RequireCompanyContext()
    {
        var companyId = currentUser.CompanyId
                        ?? throw new ForbiddenAccessException("Company context is required.");

        return new CompanyContext(companyId);
    }

    public ActorContext RequireActorContext()
    {
        var accountId = currentUser.AccountId
                        ?? throw new UnauthorizedAccessException("Account id is not set for current user");

        return new ActorContext(
            accountId,
            currentUser.Fio,
            false,
            currentUser.Permissions.ToHashSet(),
            currentUser.MembershipId,
            currentUser.Email);
    }
}
