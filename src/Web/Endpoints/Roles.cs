using CleanArchitecture_DatabaseConnection.Application.Common.Models;
using CleanArchitecture_DatabaseConnection.Application.Roles.Commands.AssignRoles;
using CleanArchitecture_DatabaseConnection.Application.Roles.Commands.RemoveRoles;
using CleanArchitecture_DatabaseConnection.Application.Roles.Queries.GetAllRoles;
using CleanArchitecture_DatabaseConnection.Application.Roles.Queries.GetAllUsersWithRoles;
using CleanArchitecture_DatabaseConnection.Application.Roles.Queries.GetUserRoles;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http.HttpResults;

namespace CleanArchitecture_DatabaseConnection.Web.Endpoints;

/// <summary>
/// API endpoints for role management
/// </summary>
public class Roles : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        app.MapGroup(this)
            .RequireAuthorization()
            .MapGet(GetAllRoles, "")
            .MapGet(GetUserRoles, "user/{userId}")
            .MapGet(GetAllUsersWithRoles, "users")
            .MapPost(AssignRoles, "assign")
            .MapPost(RemoveRoles, "remove");
    }

    /// <summary>
    /// Get all available roles
    /// </summary>
    [Authorize(Roles = $"{Domain.Constants.Roles.Administrator},{Domain.Constants.Roles.Owner}")]
    public async Task<Ok<List<RoleDto>>> GetAllRoles(ISender sender)
    {
        var roles = await sender.Send(new GetAllRolesQuery());
        return TypedResults.Ok(roles);
    }

    /// <summary>
    /// Get roles for a specific user
    /// </summary>
    [Authorize(Roles = $"{Domain.Constants.Roles.Manager},{Domain.Constants.Roles.Administrator},{Domain.Constants.Roles.Owner}")]
    public async Task<Ok<List<string>>> GetUserRoles(ISender sender, string userId)
    {
        var roles = await sender.Send(new GetUserRolesQuery { UserId = userId });
        return TypedResults.Ok(roles);
    }

    /// <summary>
    /// Get all users with their roles
    /// </summary>
    [Authorize(Roles = $"{Domain.Constants.Roles.Manager},{Domain.Constants.Roles.Administrator},{Domain.Constants.Roles.Owner}")]
    public async Task<Ok<List<UserWithRolesDto>>> GetAllUsersWithRoles(ISender sender)
    {
        var users = await sender.Send(new GetAllUsersWithRolesQuery());
        return TypedResults.Ok(users);
    }

    /// <summary>
    /// Assign roles to a user
    /// </summary>
    [Authorize(Roles = $"{Domain.Constants.Roles.Administrator},{Domain.Constants.Roles.Owner}")]
    public async Task<Results<Ok<string>, BadRequest<string>>> AssignRoles(
        ISender sender, 
        AssignRolesRequest request)
    {
        try
        {
            var command = new AssignRolesCommand
            {
                UserId = request.UserId,
                Roles = request.Roles
            };

            var result = await sender.Send(command);
            
            if (result.Succeeded)
            {
                return TypedResults.Ok("Roles assigned successfully");
            }

            var errors = string.Join(", ", result.Errors);
            return TypedResults.BadRequest(errors);
        }
        catch (Exception ex)
        {
            return TypedResults.BadRequest(ex.Message);
        }
    }

    /// <summary>
    /// Remove roles from a user
    /// </summary>
    [Authorize(Roles = $"{Domain.Constants.Roles.Administrator},{Domain.Constants.Roles.Owner}")]
    public async Task<Results<Ok<string>, BadRequest<string>>> RemoveRoles(
        ISender sender, 
        RemoveRolesRequest request)
    {
        try
        {
            var command = new RemoveRolesCommand
            {
                UserId = request.UserId,
                Roles = request.Roles
            };

            var result = await sender.Send(command);
            
            if (result.Succeeded)
            {
                return TypedResults.Ok("Roles removed successfully");
            }

            var errors = string.Join(", ", result.Errors);
            return TypedResults.BadRequest(errors);
        }
        catch (Exception ex)
        {
            return TypedResults.BadRequest(ex.Message);
        }
    }
}
