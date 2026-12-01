using ScooterRental.Api.DTOs;

namespace ScooterRental.Api.Services.Interfaces
{
    public interface IScooterService
    {
        Task<List<ScooterResponseDto>> GetAllAsync();
        Task<List<ScooterResponseDto>> GetMapAsync();
        Task<ScooterResponseDto> GetByIdAsync(string id);
        Task<ScooterResponseDto> CreateAsync(CreateScooterDto dto);
        Task UpdateAsync(string id, UpdateScooterDto dto);
        Task DeleteAsync(string id);
    }
}
