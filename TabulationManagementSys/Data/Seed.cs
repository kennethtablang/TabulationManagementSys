using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using TabulationManagementSys.Models;

namespace TabulationManagementSys.Data
{
    public class Seed
    {
        public static async Task InitializeAsync(IServiceProvider serviceProvider)
        {
            using var context = serviceProvider.GetRequiredService<ApplicationDbContext>();
            var roleManager = serviceProvider.GetRequiredService<RoleManager<IdentityRole>>();
            var userManager = serviceProvider.GetRequiredService<UserManager<ApplicationUser>>();

            // Ensure database is created and migrations applied
            await context.Database.MigrateAsync();

            // Seed Roles
            await SeedRolesAsync(roleManager);

            // Seed Default Admin User
            await SeedDefaultAdminAsync(userManager);

            // Seed System Settings
            await SeedSystemSettingsAsync(context);
        }

        private static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            var roles = new[] { UserRoles.Admin, UserRoles.Tabulator, UserRoles.Judge };

            foreach (var roleName in roles)
            {
                if (!await roleManager.RoleExistsAsync(roleName))
                {
                    var role = new IdentityRole(roleName);
                    await roleManager.CreateAsync(role);
                    Console.WriteLine($"Role '{roleName}' created successfully.");
                }
            }
        }

        private static async Task SeedDefaultAdminAsync(UserManager<ApplicationUser> userManager)
        {
            const string defaultAdminEmail = "admin@tabulation.com";
            const string defaultAdminPassword = "Admin@123456";

            var adminUser = await userManager.FindByEmailAsync(defaultAdminEmail);

            if (adminUser == null)
            {
                adminUser = new ApplicationUser
                {
                    UserName = "admin",
                    Email = defaultAdminEmail,
                    EmailConfirmed = true,
                    FirstName = "System",
                    MiddleInitial = null,
                    LastName = "Administrator",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow
                };

                var result = await userManager.CreateAsync(adminUser, defaultAdminPassword);

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(adminUser, UserRoles.Admin);
                    Console.WriteLine($"Default admin user created: {defaultAdminEmail}");
                    Console.WriteLine($"Email: {defaultAdminEmail}");
                    Console.WriteLine($"Password: {defaultAdminPassword}");
                    Console.WriteLine("IMPORTANT: Change the default password immediately after first login!");
                }
                else
                {
                    Console.WriteLine("Failed to create default admin user:");
                    foreach (var error in result.Errors)
                    {
                        Console.WriteLine($"   - {error.Description}");
                    }
                }
            }
            else
            {
                Console.WriteLine($"Admin user already exists: {defaultAdminEmail}");
            }
        }

        private static async Task SeedSystemSettingsAsync(ApplicationDbContext context)
        {
            var settings = new List<SystemSetting>
            {
                new SystemSetting
                {
                    SettingKey = "DefaultDecimalPlaces",
                    SettingValue = "2",
                    Description = "Default number of decimal places for scoring",
                    Category = "Scoring"
                },
                new SystemSetting
                {
                    SettingKey = "SessionTimeout",
                    SettingValue = "30",
                    Description = "Session timeout in minutes",
                    Category = "Security"
                },
                new SystemSetting
                {
                    SettingKey = "MaxFileUploadSize",
                    SettingValue = "5",
                    Description = "Maximum file upload size in MB",
                    Category = "General"
                },
                new SystemSetting
                {
                    SettingKey = "AllowedImageExtensions",
                    SettingValue = ".jpg,.jpeg,.png,.gif",
                    Description = "Allowed image file extensions",
                    Category = "General"
                },
                new SystemSetting
                {
                    SettingKey = "MaxImageWidth",
                    SettingValue = "1920",
                    Description = "Maximum image width in pixels",
                    Category = "General"
                },
                new SystemSetting
                {
                    SettingKey = "MaxImageHeight",
                    SettingValue = "1080",
                    Description = "Maximum image height in pixels",
                    Category = "General"
                },
                new SystemSetting
                {
                    SettingKey = "JwtExpirationMinutes",
                    SettingValue = "60",
                    Description = "JWT token expiration time in minutes",
                    Category = "Security"
                },
                new SystemSetting
                {
                    SettingKey = "EnableRealTimeScoring",
                    SettingValue = "true",
                    Description = "Enable real-time scoring updates via SignalR",
                    Category = "Scoring"
                },
                new SystemSetting
                {
                    SettingKey = "MinPasswordLength",
                    SettingValue = "8",
                    Description = "Minimum password length",
                    Category = "Security"
                },
                new SystemSetting
                {
                    SettingKey = "RequirePasswordDigit",
                    SettingValue = "true",
                    Description = "Require at least one digit in password",
                    Category = "Security"
                }
            };

            foreach (var setting in settings)
            {
                var existingSetting = await context.SystemSettings
                    .FirstOrDefaultAsync(s => s.SettingKey == setting.SettingKey);

                if (existingSetting == null)
                {
                    context.SystemSettings.Add(setting);
                }
            }

            await context.SaveChangesAsync();
            Console.WriteLine("System settings seeded successfully.");
        }
    }
}