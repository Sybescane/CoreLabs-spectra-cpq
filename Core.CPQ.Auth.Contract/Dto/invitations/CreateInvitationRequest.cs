namespace Core.CPQ.Auth.Contract.Dto.invitations;

public class CreateInvitationRequest
{
    public string Email { get; set; } = null!;
    public required Guid RoleId { get; set; }
    public required Guid DepartmentId { get; set; }
}