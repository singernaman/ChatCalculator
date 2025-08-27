using ChatCalculator.Models;
using ChatCalculator.Repositories;
using ChatCalculator.Utilities;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;

namespace ChatCalculator.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly IPasswordHasher _passwordHasher;
        private readonly string _jwtSecret = "Your-Very-Long-JWTSecretKey-123!";

        public AuthService(IUserRepository userRepo, IPasswordHasher passwordHasher)
        {
            _userRepo = userRepo;
            _passwordHasher = passwordHasher;
        }

        public async Task<bool> RegisterAsync(string username, string password)
        {
            if (await _userRepo.GetUserAsync(username) != null)
                return false;

            var hash = _passwordHasher.HashPassword(password, out var salt);
            var user = new User { UserName = username, PasswordHash = hash, Salt = salt };
            await _userRepo.AddUserAsync(user);
            return true;
        }

        public async Task<string?> LoginAsync(string username, string password)
        {
            var user = await _userRepo.GetUserAsync(username);
            if (user == null)
                return null;

            if (!_passwordHasher.VerifyPassword(password, user.Salt, user.PasswordHash))
                return null;

            var tokenHandler = new JwtSecurityTokenHandler();
            var key = Encoding.UTF8.GetBytes(_jwtSecret);
            var tokenDescriptor = new SecurityTokenDescriptor
            {
                Subject = new ClaimsIdentity(new[] { new Claim(ClaimTypes.Name, user.UserName) }),
                Expires = DateTime.UtcNow.AddHours(1),
                SigningCredentials = new SigningCredentials(new SymmetricSecurityKey(key), SecurityAlgorithms.HmacSha256)
            };

            var token = tokenHandler.CreateToken(tokenDescriptor);
            return tokenHandler.WriteToken(token);
        }

        public async Task<bool> ChangePasswordAsync(string username, string oldPassword, string newPassword)
        {
            var user = await _userRepo.GetUserAsync(username);
            if (user == null)
                return false;

            if (!_passwordHasher.VerifyPassword(oldPassword, user.Salt, user.PasswordHash))
                return false;

            var newHash = _passwordHasher.HashPassword(newPassword, out var newSalt);
            user.PasswordHash = newHash;
            user.Salt = newSalt;
            await _userRepo.UpdateUserAsync(user);
            return true;
        }
    }

}
