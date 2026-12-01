using ScooterRental.Api.DTOs;

namespace ScooterRental.Api.Services.Interfaces
{
    public interface IRentalService
    {
        Task<List<RentalResponseDto>> GetAllAsync();
        Task<List<RentalResponseDto>> GetByUserAsync(string userId);
        Task<RentalResponseDto> GetByIdAsync(string id, string userId, bool isAdmin);
        Task UpdateAsync(string id, UpdateRentalDto dto);
        Task DeleteAsync(string id);

        Task<RentalResponseDto> StartRentalAsync(string userId, StartRentalDto dto);
        Task<RentalResponseDto> FinishRentalAsync(string id, string userId, bool isAdmin);
        Task<RentalResponseDto> CancelRentalAsync(string id, string userId, bool isAdmin, CancelRentalDto dto);

        Task<UserStatisticsDto> GetUserStatisticsAsync(string userId);
        Task<RevenueDto> GetRevenueAsync(DateTime from, DateTime to);
    }
}
