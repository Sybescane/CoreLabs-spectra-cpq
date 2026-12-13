using Core.CPQ.Framework.Context;
using Core.CPQ.OrganizationAccess.Contract.Dto.OrgStruct;
using Core.CPQ.OrganizationAccess.Contract.Dto;
using Core.CPQ.OrganizationAccess.Contract.Services;
using Core.CPQ.OrganizationAccess.Domain.Entities;
using Core.CPQ.OrganizationAccess.Application.Persistence;
using Core.CPQ.OrganizationAccess.Application.Persistence.Repositories;

namespace Core.CPQ.OrganizationAccess.Application.Services;

internal class OrgStructService(
    IOrgUnitRepository orgUnitRepository,
    IOrganizationAccessUnitOfWork unitOfWork)
    : IOrgStructService
{
    public async Task<Guid> CreateAsync(Guid companyId, CreateOrgStructDto dto)
    {
        ArgumentNullException.ThrowIfNull(dto);
        if (string.IsNullOrWhiteSpace(dto.Name))
        {
            throw new ArgumentException("Требуется указать Name");
        }

        Guid? parentId = null;
        if (dto.ParentId.HasValue)
        {
            var parent = await orgUnitRepository.GetByIdAndCompanyAsync(dto.ParentId.Value, companyId);
            if (parent is null)
                throw new InvalidOperationException("Родительский элемент не найден");
            parentId = parent.Id;
        }

        var entity = new OrgUnit
        {
            Id = Guid.NewGuid(),
            CompanyId = companyId,
            Name = dto.Name.Trim(),
            ParentId = parentId
        };

        await orgUnitRepository.AddAsync(entity);
        await unitOfWork.SaveChangesAsync();

        return entity.Id;
    }

    public async Task<List<OrgStructResponse>> GetTreeAsync(CompanyContext company)
    {
        var nodes = await orgUnitRepository.GetByCompanyIdAsync(company.CompanyId);

        if (nodes.Count == 0)
            return [];

        var childrenMap = new Dictionary<Guid, List<OrgUnit>>();
        foreach (var n in nodes)
        {
            if (!n.ParentId.HasValue) continue;

            if (!childrenMap.TryGetValue(n.ParentId.Value, out var list))
            {
                list = [];
                childrenMap[n.ParentId.Value] = list;
            }
            list.Add(n);
        }

        foreach (var kv in childrenMap)
            kv.Value.Sort((a, b) => string.Compare(a.Name, b.Name, StringComparison.OrdinalIgnoreCase));

        var roots = nodes
            .Where(n => !n.ParentId.HasValue)
            .OrderBy(n => n.Name, StringComparer.OrdinalIgnoreCase)
            .ToList();

        var result = new List<OrgUnit>(nodes.Count);
        foreach (var root in roots)
            FlattenTree(root, childrenMap, result);

        return result.Select(MapToResponse).ToList();
    }

    public async Task<bool> DeleteAsync(CompanyContext company, DeleteOrgStructDto dto)
    {
        var companyId = company.CompanyId;
        var node = await orgUnitRepository.GetByIdAndCompanyAsync(dto.Id, companyId);
        if (node is null)
            return true; // идемпотентность

        var hasChildren = await orgUnitRepository.HasChildrenAsync(node.Id);
        if (hasChildren)
            throw new InvalidOperationException("Нельзя удалить элемент, у которого есть дочерние элементы");

        orgUnitRepository.Delete(node);
        await unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> MoveAsync(CompanyContext company, MoveOrgStructDto dto)
    {
        var companyId = company.CompanyId;
        var unit = await orgUnitRepository.GetByIdAndCompanyAsync(dto.Id, companyId)
                   ?? throw new InvalidOperationException("Элемент оргструктуры не найден");

        if (dto.NewParentId == unit.Id)
            throw new InvalidOperationException("Элемент не может быть своим собственным родителем");

        var newParent = await orgUnitRepository.GetByIdAndCompanyAsync(dto.NewParentId, companyId)
                        ?? throw new InvalidOperationException("Новый родитель не найден");

        unit.ParentId = newParent.Id;
        orgUnitRepository.Update(unit);
        await unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<bool> UpdateAsync(CompanyContext company, UpdateOrgStructDto dto)
    {
        var companyId = company.CompanyId;
        if (string.IsNullOrWhiteSpace(dto.NewName))
            throw new ArgumentException("Требуется указать NewName");

        var node = await orgUnitRepository.GetByIdAndCompanyAsync(dto.Id, companyId)
                   ?? throw new InvalidOperationException("Элемент оргструктуры не найден");

        node.Name = dto.NewName.Trim();
        orgUnitRepository.Update(node);
        await unitOfWork.SaveChangesAsync();
        return true;
    }

    public async Task<OrgStructResponse?> GetById(Guid id)
    {
        var entity = await orgUnitRepository.GetByIdAsync(id);
        return entity is null ? null : MapToResponse(entity);
    }

    private static void FlattenTree(
        OrgUnit node,
        Dictionary<Guid, List<OrgUnit>> childrenMap,
        List<OrgUnit> output)
    {
        output.Add(node);
        if (childrenMap.TryGetValue(node.Id, out var children))
            foreach (var ch in children)
                FlattenTree(ch, childrenMap, output);
    }

    private static OrgStructResponse MapToResponse(OrgUnit entity) => new()
    {
        Id = entity.Id,
        Name = entity.Name,
        ParentId = entity.ParentId,
    };
}
