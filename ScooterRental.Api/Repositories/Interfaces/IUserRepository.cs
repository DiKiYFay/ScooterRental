using ScooterRental.Api.Models;

namespace ScooterRental.Api.Repositories.Interfaces
{
    public interface IUserRepository : IRepository<User>
    {
        Task EnsureIndexesAsync();
        Task<User?> GetByEmailAsync(string email);
        Task<User?> GetByRefreshTokenHashAsync(string tokenHash);
    }
}
