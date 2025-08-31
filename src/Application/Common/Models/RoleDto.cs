using CleanArchitecture_DatabaseConnection.Domain.Enums;

namespace CleanArchitecture_DatabaseConnection.Application.Common.Models;

/// <summary>
/// DTO for role information
/// </summary>
public class RoleDto
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public UserRole UserRole { get; set; }
    public string Description { get; set; } = string.Empty;
}

/// <summary>
/// DTO for user with roles information
/// </summary>
public class UserWithRolesDto
{
    public string Id { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string UserName { get; set; } = string.Empty;
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public List<string> Roles { get; set; } = new();
    public UserRole HighestRole { get; set; }
}

/// <summary>
/// Request for assigning roles to a user
/// </summary>
public class AssignRolesRequest
{
    public string UserId { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
}

/// <summary>
/// Request for removing roles from a user
/// </summary>
public class RemoveRolesRequest
{
    public string UserId { get; set; } = string.Empty;
    public List<string> Roles { get; set; } = new();
}
