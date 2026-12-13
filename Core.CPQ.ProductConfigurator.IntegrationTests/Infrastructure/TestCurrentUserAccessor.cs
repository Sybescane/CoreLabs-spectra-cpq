using Core.CPQ.Framework.Auth.Abstractions;

namespace Core.CPQ.ProductConfigurator.IntegrationTests.Infrastructure;

public sealed class TestCurrentUserAccessor : ICurrentUserAccessor
{
    public Guid? AccountId { get; private set; }

    public Guid? MembershipId { get; private set; }

    public string? Email { get; private set; }

    public string? Fio { get; private set; }

    public Guid? CompanyId { get; private set; }

    public string? Role { get; private set; }

    public bool IsSuperAdmin { get; private set; }

    public bool IsAuthenticated => AccountId.HasValue;

    public IReadOnlyCollection<string> Permissions { get; private set; } = [];

    public void SetMember(
        Guid companyId,
        Guid membershipId,
        string? email = "integration@test.local",
        string? fio = "Integration Test",
        string? role = "tester",
        bool isSuperAdmin = false,
        IReadOnlyCollection<string>? permissions = null)
    {
        CompanyId = companyId;
        AccountId = membershipId;
        MembershipId = membershipId;
        Email = email;
        Fio = fio;
        Role = role;
        IsSuperAdmin = isSuperAdmin;
        Permissions = permissions ?? [];
    }

    public void Clear()
    {
        CompanyId = null;
        AccountId = null;
        MembershipId = null;
        Email = null;
        Fio = null;
        Role = null;
        IsSuperAdmin = false;
        Permissions = [];
    }
}
