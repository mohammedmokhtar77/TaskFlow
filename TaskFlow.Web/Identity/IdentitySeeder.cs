namespace TaskFlow.Web.Identity;
using Microsoft.AspNetCore.Identity;


public static class IdentitySeeder
{
    private static readonly string[] Roles =
    [
        "Admin",
        "ProjectManager",
        "Employee"
    ];

    public static async Task SeedRolesAsync(IServiceProvider serviceProvider)
    {
        var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        foreach (var role in Roles)
        {
            var roleExists = await roleManager.RoleExistsAsync(role);

            if (roleExists)
                continue;

            var result = await roleManager.CreateAsync(new IdentityRole(role));

            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(error => error.Description));

                throw new InvalidOperationException($"Failed to create role '{role}': {errors}");
            }
        }
    }
}
