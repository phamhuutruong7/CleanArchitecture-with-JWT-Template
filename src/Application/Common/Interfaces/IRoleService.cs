using CleanArchitecture_DatabaseConnection.Application.Common.Models;
using CleanArchitecture_DatabaseConnection.Domain.Enums;

namespace CleanArchitecture_DatabaseConnection.Application.Common.Interfaces;

/// <summary>
/// Interface for managing user roles
/// </summary>
public interface IRoleService
{
    /// <summary>
    /// Gets all available roles
    /// </summary>
    Task<List<RoleDto>> GetAllRolesAsync();
    
    /// <summary>
    /// Gets roles for a specific user
    /// </summary>
    Task<List<string>> GetUserRolesAsync(string userId);
    
    /// <summary>
    /// Gets user with their roles
    /// </summary>
    Task<UserWithRolesDto?> GetUserWithRolesAsync(string userId);
    
    /// <summary>
    /// Gets all users with their roles
    /// </summary>
    Task<List<UserWithRolesDto>> GetAllUsersWithRolesAsync();
    
    /// <summary>
    /// Assigns roles to a user
    /// </summary>
    Task<Result> AssignRolesToUserAsync(string userId, IEnumerable<string> roles);
    
    /// <summary>
    /// Removes roles from a user
    /// </summary>
    Task<Result> RemoveRolesFromUserAsync(string userId, IEnumerable<string> roles);
    
    /// <summary>
    /// Checks if user is in specific role
    /// </summary>
    Task<bool> IsUserInRoleAsync(string userId, string role);
    
    /// <summary>
    /// Checks if user is in specific role enum
    /// </summary>
    Task<bool> IsUserInRoleAsync(string userId, UserRole role);
    
    /// <summary>
    /// Gets the highest role for a user
    /// </summary>
    Task<UserRole> GetUserHighestRoleAsync(string userId);
    
    /// <summary>
    /// Checks if user has management privileges (Manager, Administrator, or Owner)
    /// </summary>
    Task<bool> HasManagementPrivilegesAsync(string userId);
    
    /// <summary>
    /// Checks if user has administrative privileges (Administrator or Owner)
    /// </summary>
    Task<bool> HasAdministrativePrivilegesAsync(string userId);
}
