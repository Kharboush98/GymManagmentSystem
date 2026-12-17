using GymManagmentSystem.Entities.Identity;
using Microsoft.AspNetCore.Identity;

namespace GymManagmentSystem.DataSeeding
{
    public class IdentityDataSeeding
    {
        public static async Task SeedidentityAsync(RoleManager<IdentityRole> roleManager, UserManager<ApplicationUser> userManager , ILogger logger)
        {
            if(!roleManager.Roles.Any())
            {
                await roleManager.CreateAsync(new IdentityRole("Admin"));
                await roleManager.CreateAsync(new IdentityRole("SuperAdmin"));
            }

            if(!userManager.Users.Any())
            {
                var superAdmin = new ApplicationUser()
                {
                    FirstName = "Gym",
                    LastName = "Admin",
                    UserName = "GymAdmin",
                    Email = "Admin@gym.com",
                    PhoneNumber = "0123456544",

                };
                
                var admin = new ApplicationUser()
                {
                    FirstName = "Front",
                    LastName = "Desk",
                    UserName = "FrontDesk",
                    Email = "FDesk@gym.com",
                    PhoneNumber = "0113456544",
                };
                
                var user = new ApplicationUser()
                {
                    FirstName = "Abdelrhman",
                    LastName = "Kharboush",
                    UserName = "Kharboush98",
                    Email = "raafatkharboush@gmail.com",
                    PhoneNumber = "0153456544",
                };

                var res = await userManager.CreateAsync(superAdmin, "P@ssw0rd");
                if (res.Succeeded)
                    await userManager.AddToRoleAsync(superAdmin, "SuperAdmin");
                
                res = await userManager.CreateAsync(admin, "P@ssw0rd");
                if (res.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");
                
                res = await userManager.CreateAsync(user, "P@ssw0rd");
                if (res.Succeeded)
                    await userManager.AddToRoleAsync(admin, "Admin");

                logger.LogInformation("Identity users Seeded");
            }
        }
    }
}
