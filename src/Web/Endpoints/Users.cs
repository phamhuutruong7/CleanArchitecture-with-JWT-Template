using CleanArchitecture_DatabaseConnection.Infrastructure.Identity;

namespace CleanArchitecture_DatabaseConnection.Web.Endpoints;
public class Users : EndpointGroupBase
{
    public override void Map(WebApplication app)
    {
        app.MapGroup(this)
            .MapIdentityApi<ApplicationUser>();
    }
}
