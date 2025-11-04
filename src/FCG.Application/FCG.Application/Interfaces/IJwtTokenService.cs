using FCG.Domain.Entities;

namespace FCG.Application.Interfaces;

public interface IJwtTokenService
{
    string GenerateToken(User user);
    DateTime GetTokenExpiration();
}