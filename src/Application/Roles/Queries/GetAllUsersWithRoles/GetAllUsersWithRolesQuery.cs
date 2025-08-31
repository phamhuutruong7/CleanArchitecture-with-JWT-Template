using CleanArchitecture_DatabaseConnection.Application.Common.Interfaces;
using CleanArchitecture_DatabaseConnection.Application.Common.Models;

namespace CleanArchitecture_DatabaseConnection.Application.Roles.Queries.GetAllUsersWithRoles;

/// <summary>
/// Query to get all users with their roles
/// </summary>
public record GetAllUsersWithRolesQuery : IRequest<List<UserWithRolesDto>>;

public class GetAllUsersWithRolesQueryHandler : IRequestHandler<GetAllUsersWithRolesQuery, List<UserWithRolesDto>>
{
    private readonly IRoleService _roleService;

    public GetAllUsersWithRolesQueryHandler(IRoleService roleService)
    {
        _roleService = roleService;
    }

    public async Task<List<UserWithRolesDto>> Handle(GetAllUsersWithRolesQuery request, CancellationToken cancellationToken)
    {
        return await _roleService.GetAllUsersWithRolesAsync();
    }
}
