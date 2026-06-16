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
            string sha256Hash  = Hash(DefaultAdminPassword);
            // Old UserManagementService stored passwords as plain Base64 (not SHA256)
            string legacyHash  = Convert.ToBase64String(Encoding.UTF8.GetBytes(DefaultAdminPassword));

            var admin = await db.Users.FirstOrDefaultAsync(u => u.Username == DefaultAdminUsername);

            if (admin == null)
            {
                // Fresh install — create the default admin
                db.Users.Add(new User
                {
                    Username        = DefaultAdminUsername,
                    PasswordHash    = sha256Hash,
                    ConfirmPassword = sha256Hash,
                    FullName        = "Administrator",
                    Email           = "admin@transformer.local",
                    Role            = "Admin",
                    Designation     = "System Administrator",
                    PhoneNumber     = string.Empty,
                    Gender          = string.Empty,
                    SecurityQuestion = string.Empty,
                    SecurityAnswer  = string.Empty,
                    IsActive        = true,
                    CreatedDate     = DateTime.Now
                });
                await db.SaveChangesAsync();
            }
            else if (admin.PasswordHash == legacyHash)
            {
                // Admin exists but was saved with old plain-Base64 encoding — migrate to SHA256
                admin.PasswordHash    = sha256Hash;
                admin.ConfirmPassword = sha256Hash;
                admin.ModifiedDate    = DateTime.Now;
                await db.SaveChangesAsync();
            }
        }

        private static string Hash(string input)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(input)));
        }
    }
}
