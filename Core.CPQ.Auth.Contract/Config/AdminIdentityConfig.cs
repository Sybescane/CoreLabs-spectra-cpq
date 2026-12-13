namespace Core.CPQ.Auth.Contract.Config;

public record class AdminIdentityConfig
{
    public required string Password { get; init; }
}
