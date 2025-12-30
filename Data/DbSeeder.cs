using Ecomerce.Models;
using BCrypt.Net;
using Ecomerce.Enums;

namespace Ecomerce.Data
{
    public static class DbSeeder
    {
        public static void Seed(AppDbContext context)
        {

            if (!context.Users.Any(u => u.UserRole == UserRoleEnum.SuperAdmin))
            {
                var admin = new User
                {
                    Name = "Admin",
                    Email = "admin@example.com",
                    Phone = "033578273828",
                    Address = "Air Port ",
                    UserRole = UserRoleEnum.SuperAdmin,
                    Password = BCrypt.Net.BCrypt.HashPassword("Admin123")
                };

                context.Users.Add(admin);
                context.SaveChanges();
            }
        }
    }

}