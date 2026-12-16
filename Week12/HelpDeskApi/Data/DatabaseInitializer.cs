
using HelpDeskApi.Models;
using Microsoft.AspNetCore.Identity;

namespace HelpDeskApi.Data;

public static class DatabaseInitializer
{
    public static async Task InitializeAsync(
        IServiceProvider services)
    {
        using var scope = services.CreateScope();

        var serviceProvider = scope.ServiceProvider;

        var roleManager = serviceProvider
            .GetRequiredService<RoleManager<IdentityRole>>();

        var userManager = serviceProvider
            .GetRequiredService<UserManager<ApplicationUser>>();

        var configuration = serviceProvider
            .GetRequiredService<IConfiguration>();

        var logger = serviceProvider
            .GetRequiredService<ILoggerFactory>()
            .CreateLogger("DatabaseInitializer");

        // 1. Rolleri oluştur.
        string[] roles =
        [
            Roles.Admin,
            Roles.Agent,
            Roles.Customer
        ];

        foreach (var role in roles)
        {
            if (!await roleManager.RoleExistsAsync(role))
            {
                var roleResult = await roleManager.CreateAsync(
                    new IdentityRole(role));

                if (!roleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"'{role}' rolü oluşturulamadı: " +
                        string.Join(", ",
                            roleResult.Errors.Select(e => e.Description)));
                }
            }
        }

        await SeedUserAsync(
            userManager,
            configuration,
            logger,
            "Seed:AdminEmail",
            "Seed:AdminPassword",
            Roles.Admin);

        await SeedUserAsync(
            userManager,
            configuration,
            logger,
            "Seed:AgentEmail",
            "Seed:AgentPassword",
            Roles.Agent);
    }

    private static async Task SeedUserAsync(
        UserManager<ApplicationUser> userManager,
        IConfiguration configuration,
        ILogger logger,
        string emailKey,
        string passwordKey,
        string role)
    {
        var email = configuration[emailKey];
        var password = configuration[passwordKey];

        if (string.IsNullOrWhiteSpace(email) ||
            string.IsNullOrWhiteSpace(password))
        {
            logger.LogWarning(
                "{Role} seed ayarları bulunamadı. Kullanıcı oluşturulmadı.",
                role);

            return;
        }

        email = email.Trim().ToLowerInvariant();

        var existingUser = await userManager.FindByEmailAsync(email);

        if (existingUser is not null)
        {
            if (!await userManager.IsInRoleAsync(existingUser, role))
            {
                var addRoleResult =
                    await userManager.AddToRoleAsync(existingUser, role);

                if (!addRoleResult.Succeeded)
                {
                    throw new InvalidOperationException(
                        $"{email} kullanıcısına {role} rolü atanamadı.");
                }
            }

            logger.LogInformation(
                "{Role} kullanıcısı zaten mevcut: {Email}",
                role,
                email);

            return;
        }

        var user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            FullName = role == Roles.Admin
                ? "System Administrator"
                : "Support Agent",
            EmailConfirmed = true
        };

        var createResult = await userManager.CreateAsync(user, password);

        if (!createResult.Succeeded)
        {
            throw new InvalidOperationException(
                $"{role} kullanıcısı oluşturulamadı: " +
                string.Join(", ",
                    createResult.Errors.Select(e => e.Description)));
        }

        // İlgili rolü ata.
        var roleResult = await userManager.AddToRoleAsync(user, role);

        if (!roleResult.Succeeded)
        {
            await userManager.DeleteAsync(user);

            throw new InvalidOperationException(
                $"{role} rolü kullanıcıya atanamadı.");
        }

        logger.LogInformation(
            "{Role} kullanıcısı başarıyla oluşturuldu: {Email}",
            role,
            email);
    }
}
