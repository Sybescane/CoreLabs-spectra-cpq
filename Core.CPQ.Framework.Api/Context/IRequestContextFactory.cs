using Core.CPQ.Framework.Context;

namespace Core.CPQ.Framework.Api.Context;

public interface IRequestContextFactory
{
    RequestContext RequireRequestContext();

    CompanyContext RequireCompanyContext();

    ActorContext RequireActorContext();
}
