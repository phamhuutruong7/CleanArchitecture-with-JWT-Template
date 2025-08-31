using CleanArchitecture_DatabaseConnection.Application.Common.Interfaces;
using CleanArchitecture_DatabaseConnection.Application.Common.Models;

namespace CleanArchitecture_DatabaseConnection.Application.Roles.Queries.GetAllRoles;

/// <summary>
/// Query to get all available roles
/// </summary>
public record GetAllRolesQuery : IRequest<List<RoleDto>>;

public class GetAllRolesQueryHandler : IRequestHandler<GetAllRolesQuery, List<RoleDto>>
{
    private readonly IRoleService _roleService;

    public GetAllRolesQueryHandler(IRoleService roleService)
    {
        _roleService = roleService;
    }

    public async Task<List<RoleDto>> Handle(GetAllRolesQuery request, CancellationToken cancellationToken)
    {
        return await _roleService.GetAllRolesAsync();
    }
}
