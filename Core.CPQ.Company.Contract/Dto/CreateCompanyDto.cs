namespace Core.CPQ.Company.Contract.Dto;

public record CreateCompanyDto
{
    public required string Name  { get; init; }
    public required string Inn {get; init; }
    public required string Address {get; init; }
    public required int MaxWorkerCount { get; init; }
}

public record InviteCompanyAdminRequest
{
    public required string Email {get; init; }
    public Guid? RoleId { get; init; }
    public Guid? DepartmentId { get; init; }
}

public record CompanyAdminInvitationResponse
{
    public required Guid Id { get; init; }
    public required string Email { get; init; }
    public required DateTime CreatedAt { get; init; }
    public required DateTime ExpiresAt { get; init; }
    public required string Status { get; init; }
    public required string RoleName { get; init; }
    public required string DepartmentName { get; init; }
}
