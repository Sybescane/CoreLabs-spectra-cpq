using Core.CPQ.Auth.Contract.Dto.invitations;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.Auth.Contract.Services;

public interface IInvitationService
{
    Task<InvitationResponse> CreateInvitationAsync(RequestContext context, CreateInvitationRequest request,  CancellationToken cancellationToken = default);
    Task<InvitationResponse> CreateInvitationAsync(ActorContext actor, CreateInvitationRequest request, Guid companyId, CancellationToken cancellationToken = default);
    Task<ValidateInvitationResponse> ValidateTokenAsync(string token);
    Task<List<InvitationResponse>> GetInvitationsAsync(CompanyContext company);
    Task<InvitationResponse> ResendInvitationAsync(CompanyContext company, Guid id, CancellationToken cancellationToken = default);
    Task RevokeInvitationAsync(CompanyContext company, Guid id,  CancellationToken cancellationToken = default);
    Task AcceptInvitationAsync(AcceptInvitationRequest request, CancellationToken cancellationToken = default);
}
