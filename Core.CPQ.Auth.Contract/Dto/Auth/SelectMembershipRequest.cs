namespace Core.CPQ.Auth.Contract.Dto.Auth;

public sealed record SelectMembershipRequest
{
    public required string SelectionToken { get; init; }
    public required Guid MembershipId { get; init; }
    public string? DeviceName { get; set; }
    public string? UserAgent { get; set; }
    public string? IpAddress { get; set; }
}
