namespace Core.CPQ.Auth.Contract.Dto.Auth;

public sealed record LoginResponse
{
    public bool RequiresMembershipSelection { get; init; }
    public TokenPairDto? Tokens { get; init; }
    public string? SelectionToken { get; init; }
    public IReadOnlyCollection<AvailableMembershipDto> Memberships { get; init; } = [];
}
