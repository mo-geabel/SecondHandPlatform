using Microsoft.AspNetCore.Identity;
using Website.Models;

namespace Website.Data
{
    public static class DbSeeder
    {

        
        public static async Task SeedRolesAndAdminAsync(IServiceProvider service)
        {
            // Get the required services
            var userManager = service.GetRequiredService<UserManager<ApplicationUser>>();
            var roleManager = service.GetRequiredService<RoleManager<IdentityRole>>();
            var context = service.GetRequiredService<ApplicationDbContext>();

            // 1. Create Roles if they don't exist
            await roleManager.CreateAsync(new IdentityRole("Admin"));
            await roleManager.CreateAsync(new IdentityRole("User"));

            // 2. Create the Admin User
            var adminEmail = "admin123@gmail.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)
            {
                var newAdmin = new ApplicationUser
                {
                    UserName = adminEmail,
                    Email = adminEmail,
                    EmailConfirmed = true,
                    FirstName = "Admin",
                    LastName = ""
                };

                // Create user with a strong password
                await userManager.CreateAsync(newAdmin, "Admin123456!"); 
                
                // Assign the "Admin" role
                await userManager.AddToRoleAsync(newAdmin, "Admin");
            }

            // 3. Seed Tags (Always run this, even if admin exists)
            if (!context.Tags.Any())
            {
                context.Tags.AddRange(
                    new Tag { Name = "New" },
                    new Tag { Name = "Like New" },
                    new Tag { Name = "Used" },
                    new Tag { Name = "Broken/Parts" },
                    new Tag { Name = "Vintage" },
                    new Tag { Name = "Urgent Sale" }
                );
                await context.SaveChangesAsync();
            }
        }
    }
}