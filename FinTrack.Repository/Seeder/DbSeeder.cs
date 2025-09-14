using FinTrack.Domain.Entities.Auth;
using FinTrack.Domain.Entities.RecordStamp;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FinTrack.Repository.Seeder
{
    public static class DbSeeder
    {
        public static async Task SeedRolesAsync(RoleManager<IdentityRole> roleManager)
        {
            string[] roles = { "Admin", "Member", "Subscriber" };

            foreach (var role in roles)
            {
                if (!await roleManager.RoleExistsAsync(role))
                {
                    await roleManager.CreateAsync(new IdentityRole(role));
                }
            }
        }

        public static async Task SeedAdminAsync(UserManager<User> userManager, RoleManager<IdentityRole> roleManager)
        {
            var adminEmail = "marcaltea2@gmail.com";
            var adminUser = await userManager.FindByEmailAsync(adminEmail);

            if (adminUser == null)  
            {
                var newAdmin = new User
                {
                    FirstName = "Marc Chino",
                    LastName = "Altea",
                    UserName = "administrator",
                    Email = adminEmail,
                    EmailConfirmed = true,
                    AuditStamp = new AuditStamp { CreatedBy = "Admin" },
                    TimeStamp = new TimeStamp { CreatedDate = DateTime.UtcNow }
                };

                var result = await userManager.CreateAsync(newAdmin, "Mcna-100200"); // strong default pw

                if (result.Succeeded)
                {
                    await userManager.AddToRoleAsync(newAdmin, "Admin");
                }
            }
        }
    }
}
