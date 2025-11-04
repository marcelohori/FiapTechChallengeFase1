namespace FCG.Application.DTOs.Auth;

public record RegisterUserDto(
    string Name,
    string Email,
    string Password
);