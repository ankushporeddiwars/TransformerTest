using System.Security.Cryptography;
using System.Text;
using Transformer.Applications.DTOs;
using Transformer.Applications.Interfaces;

namespace Transformer.Applications.Services
{
    public class AuthService
    {
        private readonly IUserRepository _userRepo;

        public AuthService(IUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task<bool> LoginAsync(LoginRequestDto request)
        {
            var user = await _userRepo.GetByUsernameAsync(request.Username);
            if (user == null || !user.IsActive)
                return false;

            var hashedInputPassword = Hash(request.Password);

            return user.PasswordHash == hashedInputPassword;
        }

        private string Hash(string input)
        {
            using var sha = SHA256.Create();
            return Convert.ToBase64String(sha.ComputeHash(Encoding.UTF8.GetBytes(input)));
        }
    }
}
