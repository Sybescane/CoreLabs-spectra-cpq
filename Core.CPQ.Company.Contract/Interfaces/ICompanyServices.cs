using Core.CPQ.Company.Contract.Dto;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.Company.Contract.Interfaces;


public interface ICompanyServices
{
    Task<CompanyPaginationListDto> GetByPagedAsync(int numberPage = 1, int sizePage = 10, CancellationToken cancellationToken = default);
    Task<Guid> CreateCompanyAsync(ActorContext actor, CreateCompanyDto dto, CancellationToken cancellationToken = default);
    Task<CompanyAdminInvitationResponse> InviteCompanyAdminAsync(ActorContext actor, Guid companyId, InviteCompanyAdminRequest request, CancellationToken cancellationToken = default);
    
    Task ReplaceCompanyAsync(ActorContext actor, Guid id, CompanyUpdateRequest response,  CancellationToken cancellationToken);
    Task DeleteCompanyAsync(ActorContext actor, Guid companyId, CancellationToken cancellationToken = default);
    Task UpdateSystemFeatures(ActorContext actor, Guid companyId, string[] features, CancellationToken cancellationToken = default);
}
