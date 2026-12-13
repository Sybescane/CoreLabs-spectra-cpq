namespace Core.CPQ.OrganizationAccess.Contract.Config;

public record class AdminMembershipConfig
{
    public required string FIO { get; init; } 
    public required string Email { get; init; }
    public required string CompanyId { get; set; }
    public required bool NeedToCreateAdmin { get; init; }
}
