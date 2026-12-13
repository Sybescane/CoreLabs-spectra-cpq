namespace Core.CPQ.Auth.Contract.Dto.invitations;

public class AcceptInvitationRequest
{
    public string Token { get; set; } = null!;
    public string Fio { get; set; } = null!;
    public string? Password { get; set; }
    public string? Phone { get; set; }
    public string? Position { get; set; }
}
