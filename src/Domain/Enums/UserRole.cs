namespace CleanArchitecture_DatabaseConnection.Domain.Enums;

/// <summary>
/// Defines the available user roles in the system
/// </summary>
public enum UserRole
{
    /// <summary>
    /// Regular user with basic permissions
    /// </summary>
    User = 0,
    
    /// <summary>
    /// Moderator with enhanced permissions
    /// </summary>
    Moderator = 1,
    
    /// <summary>
    /// Manager with management permissions
    /// </summary>
    Manager = 2,
    
    /// <summary>
    /// Administrator with full system access
    /// </summary>
    Administrator = 3,
    
    /// <summary>
    /// Owner with highest level permissions
    /// </summary>
    Owner = 4
}
