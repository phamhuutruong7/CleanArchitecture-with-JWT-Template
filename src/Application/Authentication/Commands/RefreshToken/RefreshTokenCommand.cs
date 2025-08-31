using CleanArchitecture_DatabaseConnection.Application.Common.Interfaces;
using CleanArchitecture_DatabaseConnection.Application.Common.Models;

namespace CleanArchitecture_DatabaseConnection.Application.Authentication.Commands.RefreshToken;

public record RefreshTokenCommand : IRequest<AuthenticationResponse>
{
    public string RefreshToken { get; init; } = string.Empty;
}

public class RefreshTokenCommandHandler : IRequestHandler<RefreshTokenCommand, AuthenticationResponse>
{
    private readonly IIdentityService _identityService;
    private readonly IJwtService _jwtService;

    public RefreshTokenCommandHandler(IIdentityService identityService, IJwtService jwtService)
    {
        _identityService = identityService;
        _jwtService = jwtService;
    }

    public async Task<AuthenticationResponse> Handle(RefreshTokenCommand request, CancellationToken cancellationToken)
    {
        var user = await _identityService.GetUserByRefreshTokenAsync(request.RefreshToken);
        if (user == null)
        {
            throw new UnauthorizedAccessException("Invalid refresh token");
        }

        var accessToken = _jwtService.GenerateToken(user);
        var newRefreshToken = _jwtService.GenerateRefreshToken();

        // Update refresh token
        await _identityService.UpdateUserRefreshTokenAsync(
            user.Id, 
            newRefreshToken, 
            DateTime.UtcNow.AddDays(7)); // Configure this from settings

        return new AuthenticationResponse
        {
            AccessToken = accessToken,
            RefreshToken = newRefreshToken,
            Expiration = DateTime.UtcNow.AddMinutes(60), // Configure this from settings
            TokenType = "Bearer"
        };
    }
}
