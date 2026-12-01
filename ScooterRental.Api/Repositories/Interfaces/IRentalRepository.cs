using ScooterRental.Api.Models;

namespace ScooterRental.Api.Repositories.Interfaces
{
    public interface IRentalRepository : IRepository<Rental>
    {
        Task<List<Rental>> GetByUserIdAsync(string userId);
        Task<Rental?> GetActiveByUserIdAsync(string userId);
    }
}
