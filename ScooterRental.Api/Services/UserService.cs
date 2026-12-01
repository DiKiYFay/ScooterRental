using AutoMapper;
using ScooterRental.Api.DTOs;
using ScooterRental.Api.Exceptions;
using ScooterRental.Api.Models;
using ScooterRental.Api.Repositories.Interfaces;
using ScooterRental.Api.Services.Interfaces;

namespace ScooterRental.Api.Services
{
    public class UserService(
        IUserRepository users,
        IRentalRepository rentals,
        IPasswordHasher passwordHasher,
        IMapper mapper) : IUserService
    {
        public async Task<List<UserResponseDto>> GetAllAsync() =>
            mapper.Map<List<UserResponseDto>>(await users.GetAllAsync());

        public async Task<UserResponseDto> GetByIdAsync(string id) =>
            mapper.Map<UserResponseDto>(await FindAsync(id));

        public async Task<UserResponseDto> CreateAsync(CreateUserDto dto)
        {
            var user = mapper.Map<User>(dto);
            if (await users.GetByEmailAsync(user.Email) != null)
                throw new BusinessRuleException("Користувач з таким email вже існує.");

            user.PasswordHash = passwordHasher.Hash(dto.Password);
            await users.CreateAsync(user);
            return mapper.Map<UserResponseDto>(user);
        }

        public async Task UpdateAsync(string id, UpdateUserDto dto)
        {
            var user = await FindAsync(id);
            mapper.Map(dto, user);
            await users.UpdateAsync(user);
        }

        public async Task DeleteAsync(string id)
        {
            await FindAsync(id);
            if (await rentals.GetActiveByUserIdAsync(id) != null)
                throw new BusinessRuleException("Неможливо видалити користувача з активною поїздкою.");

            await users.DeleteAsync(id);
        }

        public async Task<UserResponseDto> TopUpAsync(string id, decimal amount)
        {
            if (amount <= 0)
                throw new ArgumentException("Сума поповнення має бути більшою за 0.");

            var user = await FindAsync(id);
            user.Balance += amount;
            await users.UpdateAsync(user);
            return mapper.Map<UserResponseDto>(user);
        }

        private async Task<User> FindAsync(string id) =>
            await users.GetByIdAsync(id)
            ?? throw new NotFoundException($"Користувача з ID={id} не знайдено.");
    }
}
