using ScooterRental.Api.Models;

namespace ScooterRental.Api.Repositories.Interfaces
{
    public interface IScooterRepository : IRepository<Scooter>
    {
        Task<List<Scooter>> GetByStatusAsync(ScooterStatus status);
    }
}
