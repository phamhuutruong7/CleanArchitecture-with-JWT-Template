using CleanArchitecture_DatabaseConnection.Application.Common.Interfaces;
using CleanArchitecture_DatabaseConnection.Application.Common.Models;

namespace CleanArchitecture_DatabaseConnection.Application.Authentication.Commands.Register;

public record RegisterCommand : IRequest<AuthenticationResponse>
{
    public string Email { get; init; } = string.Empty;
    public string Password { get; init; } = string.Empty;
    public string? FirstName { get; init; }
    public string? LastName { get; init; }
}

public class RegisterCommandHandler : IRequestHandler<RegisterCommand, AuthenticationResponse>
{
    private readonly IIdentityService _identityService;
    private readonly IJwtService _jwtService;

    public RegisterCommandHandler(IIdentityService identityService, IJwtService jwtService)
    {
        _identityService = identityService;
        _jwtService = jwtService;
    }

    public async Task<AuthenticationResponse> Handle(RegisterCommand request, CancellationToken cancellationToken)
    {
        var createUserRequest = new CreateUserRequest
        {
            Email = request.Email,
            Password = request.Password,
            FirstName = request.FirstName,
            LastName = request.LastName
        };

        var (result, user) = await _identityService.CreateUserWithDetailsAsync(createUserRequest);

        if (!result.Succeeded || user == null)
        {
            var errors = string.Join(", ", result.Errors);
            throw new InvalidOperationException($"Failed to create user: {errors}");
        }

        var accessToken = _jwtService.GenerateToken(user);
        var refreshToken = _jwtService.GenerateRefreshToken();

        // Store refresh token
        await _identityService.UpdateUserRefreshTokenAsync(
            user.Id,
            refreshToken,
            DateTime.UtcNow.AddDays(7)); // Configure this from settings

        return new AuthenticationResponse
        {
            AccessToken = accessToken,
            RefreshToken = refreshToken,
            Expiration = DateTime.UtcNow.AddMinutes(60), // Configure this from settings
            TokenType = "Bearer"
        };
    }
}
