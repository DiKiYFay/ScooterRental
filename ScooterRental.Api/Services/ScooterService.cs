using AutoMapper;
using ScooterRental.Api.DTOs;
using ScooterRental.Api.Exceptions;
using ScooterRental.Api.Models;
using ScooterRental.Api.Repositories.Interfaces;
using ScooterRental.Api.Services.Interfaces;

namespace ScooterRental.Api.Services
{
    public class ScooterService(IScooterRepository scooters, IMapper mapper) : IScooterService
    {
        public async Task<List<ScooterResponseDto>> GetAllAsync() =>
            mapper.Map<List<ScooterResponseDto>>(await scooters.GetAllAsync());

        // На карті показуються лише вільні самокати, тому Maintenance приховано.
        public async Task<List<ScooterResponseDto>> GetMapAsync() =>
            mapper.Map<List<ScooterResponseDto>>(
                await scooters.GetByStatusAsync(ScooterStatus.Available));

        public async Task<ScooterResponseDto> GetByIdAsync(string id) =>
            mapper.Map<ScooterResponseDto>(await FindAsync(id));

        public async Task<ScooterResponseDto> CreateAsync(CreateScooterDto dto)
        {
            var scooter = mapper.Map<Scooter>(dto);
            await scooters.CreateAsync(scooter);
            return mapper.Map<ScooterResponseDto>(scooter);
        }

        public async Task UpdateAsync(string id, UpdateScooterDto dto)
        {
            var scooter = await FindAsync(id);
            EnsureNotInUse(scooter);
            mapper.Map(dto, scooter);
            await scooters.UpdateAsync(scooter);
        }

        public async Task DeleteAsync(string id)
        {
            EnsureNotInUse(await FindAsync(id));
            await scooters.DeleteAsync(id);
        }

        private static void EnsureNotInUse(Scooter scooter)
        {
            if (scooter.Status == ScooterStatus.InUse)
                throw new BusinessRuleException("Самокат зараз використовується в активній поїздці.");
        }

        private async Task<Scooter> FindAsync(string id) =>
            await scooters.GetByIdAsync(id)
            ?? throw new NotFoundException($"Самокат з ID={id} не знайдено.");
    }
}
