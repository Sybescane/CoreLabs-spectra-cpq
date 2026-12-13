using Core.CPQ.Framework.Context;
using Core.CPQ.OrganizationAccess.Contract.Dto.Members;
using Core.CPQ.OrganizationAccess.Contract.Services;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;

public sealed class TestMembershipDirectoryService : IMembershipDirectoryService
{
    private readonly Dictionary<Guid, MemberDto> _users = [];

    public bool CanAssign { get; set; } = true;

    public void AddMember(MemberDto user) => _users[user.Id] = user;

    public void Clear()
    {
        _users.Clear();
        CanAssign = true;
    }

    public Task<MemberDto?> GetByIdAsync(Guid membershipId, CancellationToken ct = default) =>
        Task.FromResult(_users.GetValueOrDefault(membershipId));

    public Task<MemberDto?> GetByIdAsync(CompanyContext company, Guid membershipId, CancellationToken ct = default) =>
        Task.FromResult(_users.GetValueOrDefault(membershipId));

    public Task<bool> CanAssignAsync(RequestContext context, Guid membershipId, CancellationToken ct = default) =>
        Task.FromResult(CanAssign && _users.ContainsKey(membershipId));

    public Task<Dictionary<Guid, string>> GetNamesByIdsAsync(
        CompanyContext company,
        IReadOnlyCollection<Guid> membershipIds,
        CancellationToken ct = default) =>
        Task.FromResult(_users
            .Where(x => membershipIds.Contains(x.Key))
            .ToDictionary(x => x.Key, x => x.Value.Fio));
}
