using Core.CPQ.Framework.Context;

namespace Core.CPQ.Company.API.Host.Context;

public interface IPlatformAdminContextFactory
{
    ActorContext RequireActorContext();
}
