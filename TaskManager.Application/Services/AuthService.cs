using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using TaskManager.Domain.Interfaces;
using TaskManager.Domain.Models;

namespace UrlShortener.Application.Services
{
    public class AuthService : IAuthService
    {
        private readonly IUserRepository _userRepo;
        private readonly JwtOptions _jwt;
        private readonly PasswordHasher<User> _passwordHasher;

        public AuthService(
            IUserRepository userRepo,
            IOptions<JwtOptions> jwtOptions)
        {
            _userRepo = userRepo;
            _jwt = jwtOptions.Value;
            _passwordHasher = new PasswordHasher<User>();
        }

        public async Task<AuthResult?> LoginAsync(string login, string password)
        {
            var user = await _userRepo.GetByUsernameAsync(login)
                   ?? await _userRepo.GetByEmailAsync(login);
            if (user is null) return null;

            var verification = _passwordHasher.VerifyHashedPassword(user, user.PasswordHash, password);
            if (verification != PasswordVerificationResult.Success) return null;

            return GenerateJwt(user);
        }

        public async Task<AuthResult> RegisterAsync(string username, string email, string password)
        {
            if (string.IsNullOrWhiteSpace(username))
                throw new ArgumentException("Username is required.");

            if (string.IsNullOrWhiteSpace(email))
                throw new ArgumentException("Email is required.");

            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Password is required.");

            username = username.Trim();
            email = email.Trim().ToLowerInvariant();

            if (await _userRepo.GetByUsernameAsync(username) is not null ||
                await _userRepo.GetByEmailAsync(email) is not null)
            {
                throw new InvalidOperationException("Username or email is already in use.");
            }

            ValidatePasswordComplexity(password);

            var user = new User
            {
                Id = Guid.NewGuid(),
                Username = username,
                Email = email,
                CreatedAt = DateTime.UtcNow,
                UpdatedAt = DateTime.UtcNow
            };

            user.PasswordHash = _passwordHasher.HashPassword(user, password);

            await _userRepo.AddAsync(user);

            return GenerateJwt(user);
        }


        private static void ValidatePasswordComplexity(string password)
        {
            if (string.IsNullOrWhiteSpace(password) || password.Length < 8)
                throw new ArgumentException("Password must be at least 8 characters long.");

            var hasLetter = password.Any(char.IsLetter);
            var hasDigit = password.Any(char.IsDigit);
            var hasSpecial = password.Any(ch => !char.IsLetterOrDigit(ch));

            if (!(hasLetter && hasDigit && hasSpecial))
                throw new ArgumentException("Password must contain letters, digits, and special characters.");
        }


        private AuthResult GenerateJwt(User user)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwt.SecretKey));
            var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var now = DateTime.UtcNow;
            var expires = now.AddMinutes(_jwt.ExpiryMinutes);

            var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
            new(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
            new(JwtRegisteredClaimNames.Iat, new DateTimeOffset(now).ToUnixTimeSeconds().ToString(), ClaimValueTypes.Integer64),
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Email, user.Email)
        };

            var token = new JwtSecurityToken(
                issuer: _jwt.Issuer,
                audience: _jwt.Audience,
                claims: claims,
                notBefore: now,
                expires: expires,
                signingCredentials: creds);

            var tokenString = new JwtSecurityTokenHandler().WriteToken(token);

            return new AuthResult(tokenString, expires, user.Username, user.Email, user.Id);
        }


    }
}
