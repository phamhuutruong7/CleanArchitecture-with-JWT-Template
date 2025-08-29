using CleanArchitecture_DatabaseConnection.Application.Common.Models;
using Microsoft.AspNetCore.Identity;

namespace CleanArchitecture_DatabaseConnection.Infrastructure.Identity;
public static class IdentityResultExtensions
{
    public static Result ToApplicationResult(this IdentityResult result)
    {
        return result.Succeeded
            ? Result.Success()
            : Result.Failure(result.Errors.Select(e => e.Description));
    }
}
