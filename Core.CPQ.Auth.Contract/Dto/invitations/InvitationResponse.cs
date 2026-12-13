using Core.CPQ.Auth.Contract.Enums;

namespace Core.CPQ.Auth.Contract.Dto.invitations;

public class InvitationResponse
{
    public Guid Id { get; set; }
    public string Email { get; set; } = null!;
    public DateTime CreatedAt { get; set; }
    public DateTime ExpiresAt { get; set; }

    public InvitationStatus Status { get; set; }

    public string RoleName { get; set; } = null!;
    public string DepartmentName { get; set; } = null!;
}