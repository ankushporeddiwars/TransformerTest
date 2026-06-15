using System.Security.Cryptography;
using System.Text;
using Microsoft.EntityFrameworkCore;
using Transformer.Domain.Entities;

namespace Transformer.Infrastructure.Data
{
    public static class DbSeeder
    {
        private const string DefaultAdminUsername = "admin";
        private const string DefaultAdminPassword = "Admin@1234";

        public static async Task SeedAsync(AppDbContext db)
        {
            bool adminExists = await db.Users.AnyAsync(u => u.Username == DefaultAdminUsername);
            if (adminExists)
                return;

            var admin = new User
            {
                Username = DefaultAdminUsername,
                PasswordHash = Hash(DefaultAdminPassword),
                ConfirmPassword = Hash(DefaultAdminPassword),
                FullName = "Administrator",
                Email = "admin@transformer.local",
                Role = "Admin",
                Designation = "System Administrator",
                PhoneNumber = string.Empty,
                Gender = string.Empty,
                SecurityQuestion = string.Empty,
                SecurityAnswer = string.Empty,
                IsActive = true,
                CreatedDate = DateTime.Now
            };

            db.Users.Add(admin);
            await db.SaveChangesAsync();
        }

        private static string Hash(string input)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(input)));
        }
    }
}
