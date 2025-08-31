using CleanArchitecture_DatabaseConnection.Domain.Constants;
using CleanArchitecture_DatabaseConnection.Domain.Entities;
using CleanArchitecture_DatabaseConnection.Infrastructure.Identity;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;

namespace CleanArchitecture_DatabaseConnection.Infrastructure.Data;
public static class InitialiserExtensions
{
    public static void AddAsyncSeeding(this DbContextOptionsBuilder builder, IServiceProvider serviceProvider)
    {
        builder.UseAsyncSeeding(async (context, _, ct) =>
        {
            var initialiser = serviceProvider.GetRequiredService<ApplicationDbContextInitialiser>();

            await initialiser.SeedAsync();
        });
    }

    public static async Task InitialiseDatabaseAsync(this WebApplication app)
    {
        using var scope = app.Services.CreateScope();

        var initialiser = scope.ServiceProvider.GetRequiredService<ApplicationDbContextInitialiser>();

        await initialiser.InitialiseAsync();
    }
}

public class ApplicationDbContextInitialiser
{
    private readonly ILogger<ApplicationDbContextInitialiser> _logger;
    private readonly ApplicationDbContext _context;
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly RoleManager<IdentityRole> _roleManager;

    public ApplicationDbContextInitialiser(ILogger<ApplicationDbContextInitialiser> logger, ApplicationDbContext context, UserManager<ApplicationUser> userManager, RoleManager<IdentityRole> roleManager)
    {
        _logger = logger;
        _context = context;
        _userManager = userManager;
        _roleManager = roleManager;
    }

    public async Task InitialiseAsync()
    {
        try
        {
            await _context.Database.MigrateAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while initialising the database.");
            throw;
        }
    }

    public async Task SeedAsync()
    {
        try
        {
            await TrySeedAsync();
        }
        catch (Exception ex)
        {
            _logger.LogError(ex, "An error occurred while seeding the database.");
            throw;
        }
    }

    public async Task TrySeedAsync()
    {
        // Seed all roles
        await SeedRolesAsync();
        
        // Seed default users
        await SeedUsersAsync();

        // Seed default data
        await SeedDefaultDataAsync();
    }

    private async Task SeedRolesAsync()
    {
        // Create all roles defined in the Roles constants
        foreach (var roleName in Roles.All)
        {
            if (!await _roleManager.RoleExistsAsync(roleName))
            {
                var role = new IdentityRole(roleName);
                await _roleManager.CreateAsync(role);
                _logger.LogInformation("Created role: {RoleName}", roleName);
            }
        }
    }

    private async Task SeedUsersAsync()
    {
        // Create default Administrator
        var administrator = new ApplicationUser 
        { 
            UserName = "administrator@localhost", 
            Email = "administrator@localhost",
            FirstName = "System",
            LastName = "Administrator",
            EmailConfirmed = true
        };

        if (_userManager.Users.All(u => u.UserName != administrator.UserName))
        {
            await _userManager.CreateAsync(administrator, "Administrator1!");
            await _userManager.AddToRoleAsync(administrator, Roles.Administrator);
            _logger.LogInformation("Created default administrator user");
        }

        // Create default Owner (super admin)
        var owner = new ApplicationUser 
        { 
            UserName = "owner@localhost", 
            Email = "owner@localhost",
            FirstName = "System",
            LastName = "Owner",
            EmailConfirmed = true
        };

        if (_userManager.Users.All(u => u.UserName != owner.UserName))
        {
            await _userManager.CreateAsync(owner, "Owner1!");
            await _userManager.AddToRoleAsync(owner, Roles.Owner);
            _logger.LogInformation("Created default owner user");
        }

        // Create a sample manager user
        var manager = new ApplicationUser 
        { 
            UserName = "manager@localhost", 
            Email = "manager@localhost",
            FirstName = "Sample",
            LastName = "Manager",
            EmailConfirmed = true
        };

        if (_userManager.Users.All(u => u.UserName != manager.UserName))
        {
            await _userManager.CreateAsync(manager, "Manager1!");
            await _userManager.AddToRoleAsync(manager, Roles.Manager);
            _logger.LogInformation("Created default manager user");
        }
    }

    private async Task SeedDefaultDataAsync()
    {
        // Default todo list data
        if (!_context.TodoLists.Any())
        {
            _context.TodoLists.Add(new TodoList
            {
                Title = "Todo List",
                Items =
                {
                    new TodoItem { Title = "Make a todo list 📃" },
                    new TodoItem { Title = "Check off the first item ✅" },
                    new TodoItem { Title = "Realise you've already done two things on the list! 🤯"},
                    new TodoItem { Title = "Reward yourself with a nice, long nap 🏆" },
                }
            });

            await _context.SaveChangesAsync();
            _logger.LogInformation("Seeded default todo list data");
        }
    }
}
