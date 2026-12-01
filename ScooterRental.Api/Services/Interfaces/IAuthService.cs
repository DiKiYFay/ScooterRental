using ScooterRental.Api.DTOs;

namespace ScooterRental.Api.Services.Interfaces
{
    public interface IAuthService
    {
        Task<UserResponseDto> RegisterAsync(RegisterDto dto);
        Task<TokenResponseDto> LoginAsync(LoginDto dto);
        Task<TokenResponseDto> RefreshAsync(RefreshTokenDto dto);
    }
}
