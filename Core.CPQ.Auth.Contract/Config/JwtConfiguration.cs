namespace Core.CPQ.Auth.Contract.Config;

public record class JwtConfiguration
{
    public required string Key { get; set; }
    public required string Audience { get; set; }
    public string? CustomerAudience { get; set; }
    public string? AdminAudience { get; set; }
    public required string Issuer { get; set; }

    public string GetCustomerAudience()
    {
        return string.IsNullOrWhiteSpace(CustomerAudience)
            ? Audience
            : CustomerAudience;
    }

    public string GetAdminAudience()
    {
        return string.IsNullOrWhiteSpace(AdminAudience)
            ? Audience
            : AdminAudience;
    }
}
