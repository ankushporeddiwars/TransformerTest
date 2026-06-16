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

        private const string SeederEmail = "admin@transformer.local";

        public static async Task SeedAsync(AppDbContext db)
        {
            string correctHash = Hash(DefaultAdminPassword);

            var admin = await db.Users.FirstOrDefaultAsync(u => u.Username == DefaultAdminUsername);

            if (admin == null)
            {
                // Fresh install — create the default admin
                db.Users.Add(new User
                {
                    Username         = DefaultAdminUsername,
                    PasswordHash     = correctHash,
                    ConfirmPassword  = correctHash,
                    FullName         = "Administrator",
                    Email            = SeederEmail,
                    Role             = "Admin",
                    Designation      = "System Administrator",
                    PhoneNumber      = string.Empty,
                    Gender           = string.Empty,
                    SecurityQuestion = string.Empty,
                    SecurityAnswer   = string.Empty,
                    IsActive         = true,
                    CreatedDate      = DateTime.Now
                });
                await db.SaveChangesAsync();
            }
            else if (admin.Email == SeederEmail && admin.PasswordHash != correctHash)
            {
                // System-generated admin has a stale or legacy hash — reset to correct SHA256
                admin.PasswordHash    = correctHash;
                admin.ConfirmPassword = correctHash;
                admin.IsActive        = true;
                admin.Role            = "Admin";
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
