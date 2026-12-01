using MongoDB.Bson;
using MongoDB.Driver;
using ScooterRental.Api.Models;
using ScooterRental.Api.Repositories.Interfaces;

namespace ScooterRental.Api.Repositories
{
    public abstract class MongoRepository<T>(IMongoDatabase database, string collectionName)
        : IRepository<T> where T : IEntity
    {
        protected IMongoCollection<T> Collection { get; } = database.GetCollection<T>(collectionName);

        public Task<List<T>> GetAllAsync() =>
            Collection.Find(_ => true).ToListAsync();

        public async Task<T?> GetByIdAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _)) return default;
            return await Collection.Find(x => x.Id == id).FirstOrDefaultAsync();
        }

        public Task CreateAsync(T entity) =>
            Collection.InsertOneAsync(entity);

        public async Task<bool> UpdateAsync(T entity)
        {
            var result = await Collection.ReplaceOneAsync(x => x.Id == entity.Id, entity);
            return result.MatchedCount > 0;
        }

        public async Task<bool> DeleteAsync(string id)
        {
            if (!ObjectId.TryParse(id, out _)) return false;
            var result = await Collection.DeleteOneAsync(x => x.Id == id);
            return result.DeletedCount > 0;
        }
    }
}
