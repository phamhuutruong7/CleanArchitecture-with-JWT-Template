using CleanArchitecture_DatabaseConnection.Application.Authentication.Commands.Login;
using CleanArchitecture_DatabaseConnection.Application.Authentication.Commands.RefreshToken;
using CleanArchitecture_DatabaseConnection.Application.Authentication.Commands.Register;
using CleanArchitecture_DatabaseConnection.Application.Common.Models;
using CleanArchitecture_DatabaseConnection.Infrastructure.Identity;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CleanArchitecture_DatabaseConnection.Web.Endpoints;
public class Users : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        var group = app.MapGroup(this);
        
        // Built-in Identity API endpoints (keeping the existing ones)
        group.MapIdentityApi<ApplicationUser>();
        
        // Custom JWT-based authentication endpoints with different paths
        group.MapPost(RegisterJwt, "jwt/register");
        group.MapPost(LoginJwt, "jwt/login");
        group.MapPost(RefreshTokenJwt, "jwt/refresh");
    }

    public async Task<Results<Ok<AuthenticationResponse>, BadRequest<string>>> RegisterJwt(
        ISender sender, 
        RegisterRequest request)
    {
        try
        {
            var command = new RegisterCommand
            {
                Email = request.Email,
                Password = request.Password,
                FirstName = request.FirstName,
                LastName = request.LastName
            };

            var result = await sender.Send(command);
            return TypedResults.Ok(result);
        }
        catch (Exception ex)
        {
            return TypedResults.BadRequest(ex.Message);
        }
    }

    public async Task<Results<Ok<AuthenticationResponse>, UnauthorizedHttpResult>> LoginJwt(
        ISender sender, 
        LoginRequest request)
    {
        try
        {
            var command = new LoginCommand
            {
                Email = request.Email,
                Password = request.Password
            };

            var result = await sender.Send(command);
            return TypedResults.Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return TypedResults.Unauthorized();
        }
    }

    public async Task<Results<Ok<AuthenticationResponse>, UnauthorizedHttpResult>> RefreshTokenJwt(
        ISender sender, 
        RefreshTokenRequest request)
    {
        try
        {
            var command = new RefreshTokenCommand
            {
                RefreshToken = request.RefreshToken
            };

            var result = await sender.Send(command);
            return TypedResults.Ok(result);
        }
        catch (UnauthorizedAccessException)
        {
            return TypedResults.Unauthorized();
        }
    }
}
