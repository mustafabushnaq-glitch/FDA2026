using Domain;
using Domain.Entities;
using Domain.Enums;
using Infrastructure.Context;
using Microsoft.AspNetCore.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Infrastructure.Data
{
    public static class UserSeedData
    {
        public static async Task IntializeAsync(FDADbContext context)
        {
            if (!context.Roles.Any())
            {
                context.Roles.AddRange(
                    new Role { Name = FDAConst.ADMIN_ROLE, code = SystemRole.Admin },
                    new Role { Name = FDAConst.STUDENT_ROLE, code = SystemRole.Student }
                );
                await context.SaveChangesAsync();
            }
            if (!context.Users.Any())
            {

                var passwordHasher = new PasswordHasher<User>();
                var adminRoleId = context.Roles.First(r => r.code == SystemRole.Admin).Id;

                var admin = new User
                {
                    Name = "system Admin",
                    Email = "admin@fda.com",
                    PhoneNumber = "00962791234567",
                    RoleId = adminRoleId
                };
                admin.Password = passwordHasher.HashPassword(admin, "Admin@123");
                context.Users.Add(admin);
                await context.SaveChangesAsync();
            }
        }
    }
}
