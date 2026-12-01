using ScooterRental.Api.Models;

namespace ScooterRental.Api.Services.Interfaces
{
    public interface ITokenService
    {
        (string Token, DateTime ExpiresAt) GenerateAccessToken(User user);
        (string Token, DateTime ExpiresAt) GenerateRefreshToken();
        string HashRefreshToken(string refreshToken);
    }
}
