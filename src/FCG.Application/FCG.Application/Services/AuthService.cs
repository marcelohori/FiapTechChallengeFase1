using FCG.Application.DTOs.Auth;
using FCG.Domain.Entities;
using FCG.Domain.Repositories;
using FCG.Application.Interfaces;

namespace FCG.Application.Services;

public class AuthService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IJwtTokenService _jwtTokenService;

    public AuthService(IUnitOfWork unitOfWork, IJwtTokenService jwtTokenService)
    {
        _unitOfWork = unitOfWork;
        _jwtTokenService = jwtTokenService;
    }

    public async Task<AuthResponseDto> RegisterAsync(RegisterUserDto dto, CancellationToken cancellationToken = default)
    {
        if (await _unitOfWork.Users.ExistsAsync(dto.Email, cancellationToken))
            throw new InvalidOperationException("User with this email already exists");

        var user = User.Create(dto.Name, dto.Email, dto.Password);

        await _unitOfWork.Users.AddAsync(user, cancellationToken);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        var token = _jwtTokenService.GenerateToken(user);
        var expiresAt = _jwtTokenService.GetTokenExpiration();

        return new AuthResponseDto(
            Token: token,
            Email: user.Email.Value,
            Name: user.Name,
            Role: user.Role.ToString(),
            ExpiresAt: expiresAt
        );
    }

    public async Task<AuthResponseDto> LoginAsync(LoginDto dto, CancellationToken cancellationToken = default)
    {
        var user = await _unitOfWork.Users.GetByEmailAsync(dto.Email, cancellationToken)
                   ?? throw new UnauthorizedAccessException("Invalid email or password");

        if (!user.VerifyPassword(dto.Password))
            throw new UnauthorizedAccessException("Invalid email or password");

        if (!user.IsActive)
            throw new UnauthorizedAccessException("User account is deactivated");

        var token = _jwtTokenService.GenerateToken(user);
        var expiresAt = _jwtTokenService.GetTokenExpiration();

        return new AuthResponseDto(
            Token: token,
            Email: user.Email.Value,
            Name: user.Name,
            Role: user.Role.ToString(),
            ExpiresAt: expiresAt
        );
    }
}
