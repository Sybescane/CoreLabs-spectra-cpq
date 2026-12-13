namespace Core.CPQ.Auth.Contract.Dto;

public record class RegisterUserDto
{
    public required string FIO { get; set; }
    public required string Email { get; set; }
    public required string Password { get; set; }
    public required string RoleId { get; set; }
}
