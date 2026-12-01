using Microsoft.Extensions.Options;
using ScooterRental.Api.Models;
using ScooterRental.Api.Repositories.Interfaces;
using ScooterRental.Api.Services.Interfaces;
using ScooterRental.Api.Settings;

namespace ScooterRental.Api.Data
{
    public class DbInitializer(
        IUserRepository users,
        IPasswordHasher passwordHasher,
        IOptions<AdminSettings> options)
    {
        // Створює індекс та першого адміністратора з конфігурації.
        public async Task InitializeAsync()
        {
            await users.EnsureIndexesAsync();

            var admin = options.Value;
            if (string.IsNullOrWhiteSpace(admin.Email) || string.IsNullOrWhiteSpace(admin.Password))
                return;

            var email = admin.Email.Trim().ToLowerInvariant();
            if (await users.GetByEmailAsync(email) != null)
                return;

            await users.CreateAsync(new User
            {
                FullName = "Адміністратор",
                Email = email,
                PhoneNumber = "+380000000000",
                Role = UserRole.Admin,
                PasswordHash = passwordHasher.Hash(admin.Password)
            });
        }
    }
}
