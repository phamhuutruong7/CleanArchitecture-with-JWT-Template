using CleanArchitecture_DatabaseConnection.Application.Common.Interfaces;
using CleanArchitecture_DatabaseConnection.Application.Common.Models;

namespace CleanArchitecture_DatabaseConnection.Application.Roles.Queries.GetUserRoles;

/// <summary>
/// Query to get roles for a specific user
/// </summary>
public record GetUserRolesQuery : IRequest<List<string>>
{
    public string UserId { get; init; } = string.Empty;
}

public class GetUserRolesQueryHandler : IRequestHandler<GetUserRolesQuery, List<string>>
{
    private readonly IRoleService _roleService;

    public GetUserRolesQueryHandler(IRoleService roleService)
    {
        _roleService = roleService;
    }

    public async Task<List<string>> Handle(GetUserRolesQuery request, CancellationToken cancellationToken)
    {
        return await _roleService.GetUserRolesAsync(request.UserId);
    }
}
