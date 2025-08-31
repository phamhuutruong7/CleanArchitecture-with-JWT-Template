using CleanArchitecture_DatabaseConnection.Application.Common.Models;

namespace CleanArchitecture_DatabaseConnection.Application.Common.Interfaces;

public interface IJwtService
{
    string GenerateToken(UserDto user);
    string GenerateRefreshToken();
    Task<(string AccessToken, string RefreshToken)> RefreshTokenAsync(string refreshToken);
}
