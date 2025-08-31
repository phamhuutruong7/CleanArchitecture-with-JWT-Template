using CleanArchitecture_DatabaseConnection.Application.Common.Interfaces;
using CleanArchitecture_DatabaseConnection.Application.Common.Models;
using CleanArchitecture_DatabaseConnection.Domain.Constants;
using CleanArchitecture_DatabaseConnection.Domain.Enums;
using CleanArchitecture_DatabaseConnection.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace CleanArchitecture_DatabaseConnection.Infrastructure.Services;

/// <summary>
/// Service for managing user roles using ASP.NET Core Identity
/// </summary>
public class RoleService : IRoleService
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public RoleService(UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task<List<RoleDto>> GetAllRolesAsync()
    {
        var roles = await _roleManager.Roles.ToListAsync();
        
        return roles.Select(role => new RoleDto
        {
            Id = role.Id,
            Name = role.Name ?? string.Empty,
            UserRole = Enum.TryParse<UserRole>(role.Name, out var userRole) ? userRole : UserRole.User,
            Description = GetRoleDescription(role.Name ?? string.Empty)
        }).OrderBy(r => r.UserRole).ToList();
    }

    public async Task<List<string>> GetUserRolesAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return new List<string>();

        var roles = await _userManager.GetRolesAsync(user);
        return roles.ToList();
    }

    public async Task<UserWithRolesDto?> GetUserWithRolesAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return null;

        var roles = await _userManager.GetRolesAsync(user);
        var highestRole = GetHighestRole(roles);

        return new UserWithRolesDto
        {
            Id = user.Id,
            Email = user.Email ?? string.Empty,
            UserName = user.UserName ?? string.Empty,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Roles = roles.ToList(),
            HighestRole = highestRole
        };
    }

    public async Task<List<UserWithRolesDto>> GetAllUsersWithRolesAsync()
    {
        var users = await _userManager.Users.ToListAsync();
        var usersWithRoles = new List<UserWithRolesDto>();

        foreach (var user in users)
        {
            var roles = await _userManager.GetRolesAsync(user);
            var highestRole = GetHighestRole(roles);

            usersWithRoles.Add(new UserWithRolesDto
            {
                Id = user.Id,
                Email = user.Email ?? string.Empty,
                UserName = user.UserName ?? string.Empty,
                FirstName = user.FirstName,
                LastName = user.LastName,
                Roles = roles.ToList(),
                HighestRole = highestRole
            });
        }

        return usersWithRoles.OrderBy(u => u.UserName).ToList();
    }

    public async Task<Result> AssignRolesToUserAsync(string userId, IEnumerable<string> roles)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Result.Failure(["User not found"]);
        }

        var validRoles = roles.Where(role => Roles.All.Contains(role)).ToList();
        if (!validRoles.Any())
        {
            return Result.Failure(["No valid roles provided"]);
        }

        var result = await _userManager.AddToRolesAsync(user, validRoles);
        return result.ToApplicationResult();
    }

    public async Task<Result> RemoveRolesFromUserAsync(string userId, IEnumerable<string> roles)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null)
        {
            return Result.Failure(["User not found"]);
        }

        var userRoles = await _userManager.GetRolesAsync(user);
        var rolesToRemove = roles.Where(role => userRoles.Contains(role)).ToList();
        
        if (!rolesToRemove.Any())
        {
            return Result.Success(); // Nothing to remove
        }

        var result = await _userManager.RemoveFromRolesAsync(user, rolesToRemove);
        return result.ToApplicationResult();
    }

    public async Task<bool> IsUserInRoleAsync(string userId, string role)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;

        return await _userManager.IsInRoleAsync(user, role);
    }

    public async Task<bool> IsUserInRoleAsync(string userId, UserRole role)
    {
        return await IsUserInRoleAsync(userId, role.ToString());
    }

    public async Task<UserRole> GetUserHighestRoleAsync(string userId)
    {
        var roles = await GetUserRolesAsync(userId);
        return GetHighestRole(roles);
    }

    public async Task<bool> HasManagementPrivilegesAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;

        var userRoles = await _userManager.GetRolesAsync(user);
        return userRoles.Any(role => Roles.ManagementRoles.Contains(role));
    }

    public async Task<bool> HasAdministrativePrivilegesAsync(string userId)
    {
        var user = await _userManager.FindByIdAsync(userId);
        if (user == null) return false;

        var userRoles = await _userManager.GetRolesAsync(user);
        return userRoles.Any(role => Roles.AdminRoles.Contains(role));
    }

    private static UserRole GetHighestRole(IEnumerable<string> roles)
    {
        var userRoles = roles.Where(role => Enum.TryParse<UserRole>(role, out _))
                            .Select(role => Enum.Parse<UserRole>(role))
                            .ToList();

        return userRoles.Any() ? userRoles.Max() : UserRole.User;
    }

    private static string GetRoleDescription(string roleName)
    {
        return roleName switch
        {
            Roles.User => "Regular user with basic permissions",
            Roles.Moderator => "Moderator with enhanced content management permissions",
            Roles.Manager => "Manager with team and resource management permissions",
            Roles.Administrator => "Administrator with full system access",
            Roles.Owner => "Owner with highest level permissions and system control",
            _ => "Unknown role"
        };
    }
}
