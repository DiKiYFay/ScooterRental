using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;
using MongoDB.Bson;
using MongoDB.Driver;
using ScooterRental.Api.DTOs;
using ScooterRental.Api.Models;

namespace ScooterRental.IntegrationTests
{
    public class ScooterControllerTests(ScooterApiFactory factory)
        : IClassFixture<ScooterApiFactory>, IAsyncLifetime
    {
        private const string Url = "/api/scooter";

        private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web)
        {
            Converters = { new JsonStringEnumConverter() }
        };

        private readonly HttpClient _client = factory.CreateClient();
        private readonly Scooter _seed = new()
        {
            Model = "Xiaomi Mi Scooter 3", SerialNumber = "SCT12345", BatteryLevel = 85
        };

        private IMongoCollection<Scooter> Scooters =>
            factory.Database.GetCollection<Scooter>("scooters");

        public async Task InitializeAsync()
        {
            await factory.ResetDatabaseAsync();
            await Scooters.InsertOneAsync(_seed);
            await LoginAsync(ScooterApiFactory.AdminEmail, ScooterApiFactory.AdminPassword);
        }

        public Task DisposeAsync() => Task.CompletedTask;

        private async Task LoginAsync(string email, string password)
        {
            var response = await _client.PostAsJsonAsync(
                "/api/auth/login", new LoginDto { Email = email, Password = password });
            response.EnsureSuccessStatusCode();
            var tokens = await response.Content.ReadFromJsonAsync<TokenResponseDto>();
            _client.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue("Bearer", tokens!.AccessToken);
        }

        private static UpdateScooterDto ValidDto() => new()
        {
            Model = "Ninebot Max",
            SerialNumber = "NBMAX001",
            BatteryLevel = 100,
            PricePerMinute = 4m,
            Status = ScooterStatus.Maintenance
        };

        private Task<Scooter?> FindInDbAsync(string id) =>
            Scooters.Find(s => s.Id == id).FirstOrDefaultAsync()!;

        // ---------- GET ----------

        [Fact]
        public async Task GetAll_Admin_ReturnsOkAndSeededScooter()
        {
            var response = await _client.GetAsync(Url);

            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
            var items = await response.Content.ReadFromJsonAsync<List<ScooterResponseDto>>(Json);
            Assert.Equal(_seed.Id, Assert.Single(items!).Id);
        }

        [Fact]
        public async Task GetMap_WithoutToken_ReturnsOnlyAvailableScooters()
        {
            await Scooters.InsertOneAsync(new Scooter { Status = ScooterStatus.Maintenance });
            _client.DefaultRequestHeaders.Authorization = null;

            var items = await _client.GetFromJsonAsync<List<ScooterResponseDto>>($"{Url}/map", Json);

            Assert.Equal(_seed.Id, Assert.Single(items!).Id);
        }

        [Fact]
        public async Task GetById_ExistingId_ReturnsOk()
        {
            var item = await _client.GetFromJsonAsync<ScooterResponseDto>($"{Url}/{_seed.Id}", Json);

            Assert.Equal("SCT12345", item!.SerialNumber);
        }

        [Fact]
        public async Task GetById_MissingId_ReturnsNotFound()
        {
            var response = await _client.GetAsync($"{Url}/{ObjectId.GenerateNewId()}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        // ---------- POST ----------

        [Fact]
        public async Task Create_ValidDto_ReturnsCreatedAndSavesDocument()
        {
            var response = await _client.PostAsJsonAsync(Url, ValidDto(), Json);

            Assert.Equal(HttpStatusCode.Created, response.StatusCode);
            var created = await response.Content.ReadFromJsonAsync<ScooterResponseDto>(Json);
            var saved = await FindInDbAsync(created!.Id);
            Assert.NotNull(saved);
            Assert.Equal("NBMAX001", saved.SerialNumber);
        }

        [Fact]
        public async Task Create_InvalidDto_ReturnsBadRequestAndSavesNothing()
        {
            var dto = ValidDto();
            dto.SerialNumber = "abc";
            dto.BatteryLevel = 101;

            var response = await _client.PostAsJsonAsync(Url, dto, Json);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
            Assert.Equal(1, await Scooters.CountDocumentsAsync(_ => true));
        }

        // ---------- PUT ----------

        [Fact]
        public async Task Update_ExistingId_ReturnsNoContentAndChangesDocument()
        {
            var response = await _client.PutAsJsonAsync($"{Url}/{_seed.Id}", ValidDto(), Json);

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            var saved = await FindInDbAsync(_seed.Id);
            Assert.Equal("Ninebot Max", saved!.Model);
            Assert.Equal(ScooterStatus.Maintenance, saved.Status);
        }

        [Fact]
        public async Task Update_MissingId_ReturnsNotFound()
        {
            var response = await _client.PutAsJsonAsync(
                $"{Url}/{ObjectId.GenerateNewId()}", ValidDto(), Json);

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Update_InvalidDto_ReturnsBadRequest()
        {
            var dto = ValidDto();
            dto.PricePerMinute = 0;

            var response = await _client.PutAsJsonAsync($"{Url}/{_seed.Id}", dto, Json);

            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        // ---------- DELETE ----------

        [Fact]
        public async Task Delete_ExistingId_ReturnsNoContentAndRemovesDocument()
        {
            var response = await _client.DeleteAsync($"{Url}/{_seed.Id}");

            Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);
            Assert.Null(await FindInDbAsync(_seed.Id));
        }

        [Fact]
        public async Task Delete_MissingId_ReturnsNotFound()
        {
            var response = await _client.DeleteAsync($"{Url}/{ObjectId.GenerateNewId()}");

            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        [Fact]
        public async Task Delete_ScooterInUse_ReturnsConflict()
        {
            await Scooters.UpdateOneAsync(
                s => s.Id == _seed.Id,
                Builders<Scooter>.Update.Set(s => s.Status, ScooterStatus.InUse));

            var response = await _client.DeleteAsync($"{Url}/{_seed.Id}");

            Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
            Assert.NotNull(await FindInDbAsync(_seed.Id));
        }

        // ---------- Доступ ----------

        [Fact]
        public async Task GetAll_WithoutToken_ReturnsUnauthorized()
        {
            _client.DefaultRequestHeaders.Authorization = null;

            var response = await _client.GetAsync(Url);

            Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        }

        [Fact]
        public async Task Create_UserRole_ReturnsForbidden()
        {
            var register = new RegisterDto
            {
                FullName = "Тестовий Користувач",
                Email = "user@scooter.test",
                PhoneNumber = "+380501234567",
                Password = "User1234!"
            };
            (await _client.PostAsJsonAsync("/api/auth/register", register)).EnsureSuccessStatusCode();
            await LoginAsync(register.Email, register.Password);

            var response = await _client.PostAsJsonAsync(Url, ValidDto(), Json);

            Assert.Equal(HttpStatusCode.Forbidden, response.StatusCode);
        }

        [Fact]
        public async Task Refresh_UsedToken_ReturnsUnauthorizedOnSecondUse()
        {
            var login = await _client.PostAsJsonAsync("/api/auth/login", new LoginDto
            {
                Email = ScooterApiFactory.AdminEmail, Password = ScooterApiFactory.AdminPassword
            });
            var tokens = await login.Content.ReadFromJsonAsync<TokenResponseDto>();
            var dto = new RefreshTokenDto { RefreshToken = tokens!.RefreshToken };

            var first = await _client.PostAsJsonAsync("/api/auth/refresh", dto);
            var second = await _client.PostAsJsonAsync("/api/auth/refresh", dto);

            Assert.Equal(HttpStatusCode.OK, first.StatusCode);
            Assert.Equal(HttpStatusCode.Unauthorized, second.StatusCode);
        }
    }
}
