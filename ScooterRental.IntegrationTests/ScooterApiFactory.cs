using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;
using Mongo2Go;
using MongoDB.Driver;
using ScooterRental.Api.Data;
using ScooterRental.Api.Models;

namespace ScooterRental.IntegrationTests
{
    // Запускає API в пам'яті та підключає його до тимчасової MongoDB.
    public class ScooterApiFactory : WebApplicationFactory<Program>
    {
        public const string AdminEmail = "admin@scooter.test";
        public const string AdminPassword = "Admin123!";
        private const string DatabaseName = "ScooterRentalTestDb";

        private readonly MongoDbRunner _runner = MongoDbRunner.Start();

        public IMongoDatabase Database =>
            new MongoClient(_runner.ConnectionString).GetDatabase(DatabaseName);

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            builder.UseEnvironment("Testing");
            builder.UseSetting("MongoDbSettings:ConnectionString", _runner.ConnectionString);
            builder.UseSetting("MongoDbSettings:DatabaseName", DatabaseName);
            builder.UseSetting("JwtSettings:SecretKey", "integration-tests-secret-key-1234567890");
            builder.UseSetting("AdminSettings:Email", AdminEmail);
            builder.UseSetting("AdminSettings:Password", AdminPassword);
        }

        // Очищає базу перед кожним тестом і знову створює адміністратора.
        public async Task ResetDatabaseAsync()
        {
            using var scope = Services.CreateScope();
            await Database.GetCollection<User>("users").DeleteManyAsync(_ => true);
            await Database.GetCollection<Scooter>("scooters").DeleteManyAsync(_ => true);
            await Database.GetCollection<Rental>("rentals").DeleteManyAsync(_ => true);
            await scope.ServiceProvider.GetRequiredService<DbInitializer>().InitializeAsync();
        }

        protected override void Dispose(bool disposing)
        {
            base.Dispose(disposing);
            if (disposing) _runner.Dispose();
        }
    }
}
