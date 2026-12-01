using MongoDB.Driver;
using ScooterRental.Api.Models;
using ScooterRental.Api.Repositories.Interfaces;

namespace ScooterRental.Api.Repositories
{
    public class UserRepository(IMongoDatabase database)
        : MongoRepository<User>(database, "users"), IUserRepository
    {
        // Унікальний індекс не дозволяє створити двох користувачів з однаковим email.
        public Task EnsureIndexesAsync() =>
            Collection.Indexes.CreateOneAsync(new CreateIndexModel<User>(
                Builders<User>.IndexKeys.Ascending(u => u.Email),
                new CreateIndexOptions { Unique = true }));

        public async Task<User?> GetByEmailAsync(string email) =>
            await Collection.Find(u => u.Email == email).FirstOrDefaultAsync();

        public async Task<User?> GetByRefreshTokenHashAsync(string tokenHash) =>
            await Collection.Find(u => u.RefreshTokenHash == tokenHash).FirstOrDefaultAsync();
    }
}
