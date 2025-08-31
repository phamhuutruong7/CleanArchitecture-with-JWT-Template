using CleanArchitecture_DatabaseConnection.Application.Common.Models;

namespace CleanArchitecture_DatabaseConnection.Application.Common.Interfaces;
public interface IIdentityService
{
    Task<string?> GetUserNameAsync(string userId);

    Task<bool> IsInRoleAsync(string userId, string role);

    Task<bool> AuthorizeAsync(string userId, string policyName);

    Task<(Result Result, string UserId)> CreateUserAsync(string userName, string password);

    Task<Result> DeleteUserAsync(string userId);

    // New methods for JWT authentication
    Task<(Result Result, UserDto? User)> CreateUserWithDetailsAsync(CreateUserRequest request);
    
    Task<(Result Result, UserDto? User)> AuthenticateUserAsync(AuthenticateUserRequest request);
    
    Task<UserDto?> GetUserByIdAsync(string userId);
    
    Task<Result> UpdateUserRefreshTokenAsync(string userId, string refreshToken, DateTime expiryTime);
    
    Task<UserDto?> GetUserByRefreshTokenAsync(string refreshToken);
}
