using MongoDB.Driver;
using ScooterRental.Api.Models;
using ScooterRental.Api.Repositories.Interfaces;

namespace ScooterRental.Api.Repositories
{
    public class ScooterRepository(IMongoDatabase database)
        : MongoRepository<Scooter>(database, "scooters"), IScooterRepository
    {
        public Task<List<Scooter>> GetByStatusAsync(ScooterStatus status) =>
            Collection.Find(s => s.Status == status).ToListAsync();
    }
}
