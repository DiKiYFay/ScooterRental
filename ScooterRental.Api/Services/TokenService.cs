using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ScooterRental.Api.Models;
using ScooterRental.Api.Services.Interfaces;
using ScooterRental.Api.Settings;

namespace ScooterRental.Api.Services
{
    public class TokenService(IOptions<JwtSettings> options, TimeProvider timeProvider) : ITokenService
    {
        private readonly JwtSettings _settings = options.Value;

        public (string Token, DateTime ExpiresAt) GenerateAccessToken(User user)
        {
            var claims = new[]
            {
                new Claim(ClaimTypes.NameIdentifier, user.Id),
                new Claim(ClaimTypes.Email, user.Email),
                new Claim(ClaimTypes.Role, user.Role.ToString())
            };

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_settings.SecretKey));
            var now = timeProvider.GetUtcNow().UtcDateTime;
            var expiresAt = now.AddMinutes(_settings.AccessTokenExpirationMinutes);

            var token = new JwtSecurityToken(
                issuer: _settings.Issuer,
                audience: _settings.Audience,
                claims: claims,
                notBefore: now,
                expires: expiresAt,
                signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));

            return (new JwtSecurityTokenHandler().WriteToken(token), expiresAt);
        }

        public (string Token, DateTime ExpiresAt) GenerateRefreshToken()
        {
            var token = Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));
            var expiresAt = timeProvider.GetUtcNow().UtcDateTime
                .AddDays(_settings.RefreshTokenExpirationDays);
            return (token, expiresAt);
        }

        public string HashRefreshToken(string refreshToken) =>
            Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(refreshToken)));
    }
}
