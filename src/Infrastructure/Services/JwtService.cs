using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using CleanArchitecture_DatabaseConnection.Application.Common.Interfaces;
using CleanArchitecture_DatabaseConnection.Application.Common.Models;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;

namespace CleanArchitecture_DatabaseConnection.Infrastructure.Services;

public class JwtService : IJwtService
{
    private readonly JwtSettings _jwtSettings;
    private readonly IIdentityService _identityService;
    private readonly IRoleService _roleService;

    public JwtService(IOptions<JwtSettings> jwtSettings, IIdentityService identityService, IRoleService roleService)
    {
        _jwtSettings = jwtSettings.Value;
        _identityService = identityService;
        _roleService = roleService;
    }

    public string GenerateToken(UserDto user)
    {
        var tokenHandler = new JwtSecurityTokenHandler();
        var key = Encoding.ASCII.GetBytes(_jwtSettings.SecurityKey);
        
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id),
            new(ClaimTypes.Name, user.UserName),
            new(ClaimTypes.Email, user.Email),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Sub, user.Id),
            new(JwtRegisteredClaimNames.Email, user.Email)
        };

        // Add user roles to claims
        var userRoles = Task.Run(async () => await _roleService.GetUserRolesAsync(user.Id)).Result;
        claims.AddRange(userRoles.Select(role => new Claim(ClaimTypes.Role, role)));

        var tokenDescriptor = new SecurityTokenDescriptor
        {
            Subject = new ClaimsIdentity(claims),
            Expires = DateTime.UtcNow.AddMinutes(_jwtSettings.ExpiryInMinutes),
            SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256Signature),
            Issuer = _jwtSettings.ValidIssuer,
            Audience = _jwtSettings.ValidAudience
        };

        var token = tokenHandler.CreateToken(tokenDescriptor);
        return tokenHandler.WriteToken(token);
    }

    public string GenerateRefreshToken()
    {
        var randomNumber = new byte[32];
        using var rng = RandomNumberGenerator.Create();
        rng.GetBytes(randomNumber);
        return Convert.ToBase64String(randomNumber);
    }

    public async Task<(string AccessToken, string RefreshToken)> RefreshTokenAsync(string refreshToken)
    {
        var user = await _identityService.GetUserByRefreshTokenAsync(refreshToken);
        if (user == null)
        {
            throw new SecurityTokenException("Invalid or expired refresh token");
        }

        var newAccessToken = GenerateToken(user);
        var newRefreshToken = GenerateRefreshToken();

        await _identityService.UpdateUserRefreshTokenAsync(
            user.Id, 
            newRefreshToken, 
            DateTime.UtcNow.AddDays(_jwtSettings.RefreshTokenExpiryInDays));

        return (newAccessToken, newRefreshToken);
    }
}
