namespace Core.CPQ.Auth.Contract.Dto.invitations;

public class ValidateInvitationResponse
{
    public bool IsValid { get; set; }
    public string? Email { get; set; }
    public Guid? CompanyId { get; set; }
    public Guid? RoleId { get; set; }
    public Guid? DepartmentId { get; set; }
    public bool AccountExists { get; set; }
    public bool RequiresPassword { get; set; }
}
