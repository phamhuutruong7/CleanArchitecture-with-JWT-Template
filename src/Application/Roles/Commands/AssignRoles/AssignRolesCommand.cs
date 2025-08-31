using CleanArchitecture_DatabaseConnection.Application.Common.Interfaces;
using CleanArchitecture_DatabaseConnection.Application.Common.Models;

namespace CleanArchitecture_DatabaseConnection.Application.Roles.Commands.AssignRoles;

/// <summary>
/// Command to assign roles to a user
/// </summary>
public record AssignRolesCommand : IRequest<Result>
{
    public string UserId { get; init; } = string.Empty;
    public List<string> Roles { get; init; } = new();
}

public class AssignRolesCommandHandler : IRequestHandler<AssignRolesCommand, Result>
{
    private readonly IRoleService _roleService;

    public AssignRolesCommandHandler(IRoleService roleService)
    {
        _roleService = roleService;
    }

    public async Task<Result> Handle(AssignRolesCommand request, CancellationToken cancellationToken)
    {
        return await _roleService.AssignRolesToUserAsync(request.UserId, request.Roles);
    }
}
