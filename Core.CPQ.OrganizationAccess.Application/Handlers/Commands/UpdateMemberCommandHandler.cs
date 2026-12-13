using CoreLabs.Cqrs;
using Core.CPQ.Framework.Results;
using Core.CPQ.OrganizationAccess.Application.Handlers;
using Core.CPQ.OrganizationAccess.Contract.Commands;
using Core.CPQ.OrganizationAccess.Contract.Services;

namespace Core.CPQ.OrganizationAccess.Application.Handlers.Commands;

internal sealed class UpdateMemberCommandHandler(IMembershipManagementService membershipManagementService)
    : ICommandHandler<UpdateMemberCommand, UpdateMemberResult>
{
    public async Task<UpdateMemberResult> Handle(UpdateMemberCommand command, CancellationToken ct = default)
    {
        try
        {
            await membershipManagementService.UpdateMemberInfoAsync(
                command.Company,
                command.MemberId,
                command.Request);

            return new Success();
        }
        catch (Exception exception) when (exception is ArgumentException or InvalidOperationException)
        {
            return UsersResultErrors.ToError(exception, "members.update_failed");
        }
    }
}
