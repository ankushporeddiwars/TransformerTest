using System.Security.Cryptography;
using System.Text;
using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;
using Transformer.Domain.Entities;

namespace Transformer.Applications.Services
{
    public class AuthService
    {
        private readonly IUserRepository _userRepo;

        public AuthService(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        /// <summary>
        /// Returns the authenticated User on success, or null if credentials are wrong / account inactive.
        /// </summary>
        public async Task<User?> LoginAsync(LoginRequestDto request)
        {
            var user = await _userRepo.GetByUsernameAsync(request.Username);
            if (user == null || !user.IsActive)
                return null;

            var hashedInputPassword = Hash(request.Password);

            return user.PasswordHash == hashedInputPassword ? user : null;
        }

        private string Hash(string input)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(input)));
        }
    }
}
