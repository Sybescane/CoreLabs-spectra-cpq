namespace Core.CPQ.Auth.Contract.Dto;

public record class AuthUserDto
{
    public required string Email { get; set; }
    public required string Password { get; set; }
    public string? DeviceName { get; set; }
    public string? UserAgent { get; set; }
    public string? IpAddress { get; set; }
}
