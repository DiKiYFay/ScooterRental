using ScooterRental.Api.DTOs;

namespace ScooterRental.Api.Services.Interfaces
{
    public interface IUserService
    {
        Task<List<UserResponseDto>> GetAllAsync();
        Task<UserResponseDto> GetByIdAsync(string id);
        Task<UserResponseDto> CreateAsync(CreateUserDto dto);
        Task UpdateAsync(string id, UpdateUserDto dto);
        Task DeleteAsync(string id);
        Task<UserResponseDto> TopUpAsync(string id, decimal amount);
    }
}
