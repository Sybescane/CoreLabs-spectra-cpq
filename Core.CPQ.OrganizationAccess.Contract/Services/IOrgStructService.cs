using Core.CPQ.OrganizationAccess.Contract.Dto;
using Core.CPQ.OrganizationAccess.Contract.Dto.OrgStruct;
using Core.CPQ.Framework.Context;

namespace Core.CPQ.OrganizationAccess.Contract.Services;

public interface IOrgStructService
{
    Task<OrgStructResponse?> GetById(Guid id);
    Task<Guid> CreateAsync(Guid companyId, CreateOrgStructDto dto);
    Task<List<OrgStructResponse>> GetTreeAsync(CompanyContext company);
    Task<bool> DeleteAsync(CompanyContext company, DeleteOrgStructDto dto);
    Task<bool> MoveAsync(CompanyContext company, MoveOrgStructDto dto);
    Task<bool> UpdateAsync(CompanyContext company, UpdateOrgStructDto dto);
}
