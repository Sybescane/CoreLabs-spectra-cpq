namespace Core.CPQ.Auth.Contract.Dto;

public sealed record TokenPairDto(string AccessToken, string RefreshToken);
