using System;
using Microsoft.AspNetCore.Identity;

namespace HelpDeskApi.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(IServiceProvider services)
    {
        using IServiceScope scope = services.CreateScope();

        var rolManager = scope.ServiceProvider.GetRequiredService<RoleManager<IdentityRole>>();

        string[] roles = [
            Roles.Admin,
            Roles.Agent,
            Roles.Customer
        ];

        foreach (var role in roles)
        {
            if(!await rolManager.RoleExistsAsync(role))
            {
                await rolManager.CreateAsync(new IdentityRole(role));
            }
        }
    }
}
