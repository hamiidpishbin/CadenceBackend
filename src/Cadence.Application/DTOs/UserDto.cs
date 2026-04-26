namespace Cadence.Application.DTOs;

public record UserDto(Guid Id, string Name, string Email, string Role, string Team);

public record AuthResponseDto(string Token, UserDto User);

public record RegisterRequest(string Name, string Email, string Password, string Role = "Engineer", string Team = "Platform");

public record LoginRequest(string Email, string Password);
