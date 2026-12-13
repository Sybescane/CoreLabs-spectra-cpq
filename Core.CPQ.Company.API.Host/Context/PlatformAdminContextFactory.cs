using Core.CPQ.Framework.Common.Exceptions;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.Company.API.Host.Context;

internal sealed class PlatformAdminContextFactory(
    ICurrentPlatformAdminAccessor currentPlatformAdmin)
    : IPlatformAdminContextFactory
{
    public ActorContext RequireActorContext()
    {
        if (!currentPlatformAdmin.IsPlatformAdmin)
        {
            throw new ForbiddenAccessException("Platform admin context is required.");
        }

        var accountId = currentPlatformAdmin.AccountId
                        ?? throw new UnauthorizedAccessException("AccountId is not set for current platform admin.");

        return new ActorContext(
            accountId,
            currentPlatformAdmin.Fio,
            true,
            currentPlatformAdmin.PlatformPermissions.ToHashSet(),
            null,
            currentPlatformAdmin.Email);
    }
}
