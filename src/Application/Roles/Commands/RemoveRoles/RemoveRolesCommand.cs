using CleanArchitecture_DatabaseConnection.Application.Common.Interfaces;
using CleanArchitecture_DatabaseConnection.Application.Common.Models;

namespace CleanArchitecture_DatabaseConnection.Application.Roles.Commands.RemoveRoles;

/// <summary>
/// Command to remove roles from a user
/// </summary>
public record RemoveRolesCommand : IRequest<Result>
{
    public string UserId { get; init; } = string.Empty;
    public List<string> Roles { get; init; } = new();
}

public class RemoveRolesCommandHandler : IRequestHandler<RemoveRolesCommand, Result>
{
    private readonly IRoleService _roleService;

    public RemoveRolesCommandHandler(IRoleService roleService)
    {
        _roleService = roleService;
    }

    public async Task<Result> Handle(RemoveRolesCommand request, CancellationToken cancellationToken)
    {
        return await _roleService.RemoveRolesFromUserAsync(request.UserId, request.Roles);
    }
}
