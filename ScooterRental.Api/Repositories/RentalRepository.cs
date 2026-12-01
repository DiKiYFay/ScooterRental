using MongoDB.Driver;
using ScooterRental.Api.Models;
using ScooterRental.Api.Repositories.Interfaces;

namespace ScooterRental.Api.Repositories
{
    public class RentalRepository(IMongoDatabase database)
        : MongoRepository<Rental>(database, "rentals"), IRentalRepository
    {
        public Task<List<Rental>> GetByUserIdAsync(string userId) =>
            Collection.Find(r => r.UserId == userId).ToListAsync();

        public async Task<Rental?> GetActiveByUserIdAsync(string userId) =>
            await Collection
                .Find(r => r.UserId == userId && r.Status == RentalStatus.Active)
                .FirstOrDefaultAsync();
    }
}
