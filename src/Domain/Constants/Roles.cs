using CleanArchitecture_DatabaseConnection.Domain.Enums;

namespace CleanArchitecture_DatabaseConnection.Domain.Constants;

/// <summary>
/// Contains role name constants for ASP.NET Core Identity
/// </summary>
public abstract class Roles
{
    public const string User = nameof(UserRole.User);
    public const string Moderator = nameof(UserRole.Moderator);
    public const string Manager = nameof(UserRole.Manager);
    public const string Administrator = nameof(UserRole.Administrator);
    public const string Owner = nameof(UserRole.Owner);
    
    /// <summary>
    /// Gets all available role names
    /// </summary>
    public static readonly string[] All = 
    {
        User,
        Moderator,
        Manager,
        Administrator,
        Owner
    };
    
    /// <summary>
    /// Gets administrative roles (Administrator and Owner)
    /// </summary>
    public static readonly string[] AdminRoles = 
    {
        Administrator,
        Owner
    };
    
    /// <summary>
    /// Gets management roles (Manager, Administrator, Owner)
    /// </summary>
    public static readonly string[] ManagementRoles = 
    {
        Manager,
        Administrator,
        Owner
    };
}
