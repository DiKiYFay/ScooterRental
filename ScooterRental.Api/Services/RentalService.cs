using AutoMapper;
using ScooterRental.Api.DTOs;
using ScooterRental.Api.Exceptions;
using ScooterRental.Api.Models;
using ScooterRental.Api.Repositories.Interfaces;
using ScooterRental.Api.Services.Interfaces;

namespace ScooterRental.Api.Services
{
    public class RentalService(
        IRentalRepository rentals,
        IUserRepository users,
        IScooterRepository scooters,
        IMapper mapper,
        TimeProvider timeProvider) : IRentalService
    {
        private const decimal Deposit = 50m;
        private const decimal StartFee = 10m;
        private const decimal LongRideDiscount = 0.15m;
        private const int LongRideMinutes = 60;
        private const int MinStartBattery = 20;
        private const int LowBatteryLimit = 15;
        private static readonly TimeSpan FreeCancelPeriod = TimeSpan.FromMinutes(2);

        public async Task<List<RentalResponseDto>> GetAllAsync() =>
            mapper.Map<List<RentalResponseDto>>(await rentals.GetAllAsync());

        public async Task<List<RentalResponseDto>> GetByUserAsync(string userId) =>
            mapper.Map<List<RentalResponseDto>>(await rentals.GetByUserIdAsync(userId));

        public async Task<RentalResponseDto> GetByIdAsync(string id, string userId, bool isAdmin) =>
            mapper.Map<RentalResponseDto>(await FindOwnAsync(id, userId, isAdmin));

        public async Task UpdateAsync(string id, UpdateRentalDto dto)
        {
            var rental = await FindAsync(id);
            if (rental.Status != RentalStatus.Cancelled)
                throw new BusinessRuleException("Причину можна змінити лише для скасованої поїздки.");

            mapper.Map(dto, rental);
            await rentals.UpdateAsync(rental);
        }

        public async Task DeleteAsync(string id)
        {
            var rental = await FindAsync(id);
            if (rental.Status == RentalStatus.Active)
                throw new BusinessRuleException("Неможливо видалити активну поїздку.");

            await rentals.DeleteAsync(id);
        }

        // Бізнес-задача 1. Старт поїздки та блокування застави
        public async Task<RentalResponseDto> StartRentalAsync(string userId, StartRentalDto dto)
        {
            var user = await FindUserAsync(userId);
            var scooter = await FindScooterAsync(dto.ScooterId);

            if (user.Status == UserStatus.Blocked)
                throw new BusinessRuleException("Акаунт користувача заблоковано.");
            if (await rentals.GetActiveByUserIdAsync(userId) != null)
                throw new BusinessRuleException("Користувач вже має активну поїздку.");
            if (scooter.Status != ScooterStatus.Available)
                throw new BusinessRuleException("Самокат недоступний для оренди.");
            if (scooter.BatteryLevel < MinStartBattery)
                throw new BusinessRuleException("Заряд самоката менший за 20%.");
            if (user.Balance < Deposit)
                throw new BusinessRuleException("Для застави на балансі потрібно щонайменше 50 грн.");

            var rental = mapper.Map<Rental>(dto);
            rental.UserId = userId;
            rental.StartTime = timeProvider.GetUtcNow().UtcDateTime;
            rental.BlockedDeposit = Deposit;
            rental.Status = RentalStatus.Active;

            user.Balance -= Deposit;
            scooter.Status = ScooterStatus.InUse;

            await users.UpdateAsync(user);
            await scooters.UpdateAsync(scooter);
            await rentals.CreateAsync(rental);
            return mapper.Map<RentalResponseDto>(rental);
        }

        // Бізнес-задача 2. Завершення поїздки та розрахунок вартості
        public async Task<RentalResponseDto> FinishRentalAsync(string id, string userId, bool isAdmin)
        {
            var rental = await FindOwnAsync(id, userId, isAdmin);
            EnsureActive(rental);
            var user = await FindUserAsync(rental.UserId);
            var scooter = await FindScooterAsync(rental.ScooterId);

            var now = timeProvider.GetUtcNow().UtcDateTime;
            var minutes = Math.Max(1, (int)Math.Ceiling((now - rental.StartTime).TotalMinutes));

            rental.EndTime = now;
            rental.DurationMinutes = minutes;
            rental.TotalCost = CalculateCost(minutes, scooter.PricePerMinute);
            rental.Status = RentalStatus.Completed;

            user.Balance += rental.BlockedDeposit - rental.TotalCost;
            rental.BlockedDeposit = 0;

            // Умовна модель розряду: 1% за кожну хвилину поїздки.
            scooter.BatteryLevel = Math.Max(0, scooter.BatteryLevel - minutes);
            scooter.Status = scooter.BatteryLevel < LowBatteryLimit
                ? ScooterStatus.LowBattery
                : ScooterStatus.Available;

            await SaveAsync(rental, user, scooter);
            return mapper.Map<RentalResponseDto>(rental);
        }

        // Бізнес-задача 3. Екстрене скасування несправного транспорту
        public async Task<RentalResponseDto> CancelRentalAsync(
            string id, string userId, bool isAdmin, CancelRentalDto dto)
        {
            var rental = await FindOwnAsync(id, userId, isAdmin);
            EnsureActive(rental);

            var now = timeProvider.GetUtcNow().UtcDateTime;
            if (now - rental.StartTime > FreeCancelPeriod)
                throw new BusinessRuleException(
                    "Безкоштовне скасування можливе лише протягом перших 2 хвилин.");

            var user = await FindUserAsync(rental.UserId);
            var scooter = await FindScooterAsync(rental.ScooterId);

            user.Balance += rental.BlockedDeposit;
            rental.BlockedDeposit = 0;
            rental.EndTime = now;
            rental.CancellationReason = dto.Reason;
            rental.Status = RentalStatus.Cancelled;
            scooter.Status = ScooterStatus.Maintenance;

            await SaveAsync(rental, user, scooter);
            return mapper.Map<RentalResponseDto>(rental);
        }

        // Статистика поїздок користувача
        public async Task<UserStatisticsDto> GetUserStatisticsAsync(string userId)
        {
            if (string.IsNullOrWhiteSpace(userId))
                throw new ArgumentException("ID користувача не може бути порожнім.");

            await FindUserAsync(userId);
            var rides = await rentals.GetByUserIdAsync(userId);
            var completed = rides.Where(r => r.Status == RentalStatus.Completed).ToList();

            return new UserStatisticsDto
            {
                TotalRides = rides.Count,
                CompletedRides = completed.Count,
                CancelledRides = rides.Count(r => r.Status == RentalStatus.Cancelled),
                TotalSpent = completed.Sum(r => r.TotalCost),
                AverageCost = completed.Select(r => r.TotalCost).DefaultIfEmpty().Average(),
                LongestRideMinutes = completed.Select(r => r.DurationMinutes).DefaultIfEmpty().Max()
            };
        }

        // Дохід від завершених поїздок за період
        public async Task<RevenueDto> GetRevenueAsync(DateTime from, DateTime to)
        {
            if (from > to)
                throw new ArgumentException("Початок періоду не може бути пізніше за кінець.");

            var completed = (await rentals.GetAllAsync())
                .Where(r => r.Status == RentalStatus.Completed && r.EndTime >= from && r.EndTime <= to)
                .ToList();

            return new RevenueDto
            {
                RidesCount = completed.Count,
                TotalRevenue = completed.Sum(r => r.TotalCost),
                MostExpensiveRentalId = completed.MaxBy(r => r.TotalCost)?.Id
            };
        }

        private static decimal CalculateCost(int minutes, decimal pricePerMinute)
        {
            var cost = StartFee + minutes * pricePerMinute;
            if (minutes > LongRideMinutes)
                cost -= cost * LongRideDiscount;
            return Math.Round(cost, 2, MidpointRounding.AwayFromZero);
        }

        private static void EnsureActive(Rental rental)
        {
            if (rental.Status != RentalStatus.Active)
                throw new BusinessRuleException("Операція доступна лише для активної поїздки.");
        }

        private async Task SaveAsync(Rental rental, User user, Scooter scooter)
        {
            await users.UpdateAsync(user);
            await scooters.UpdateAsync(scooter);
            await rentals.UpdateAsync(rental);
        }

        private async Task<Rental> FindOwnAsync(string id, string userId, bool isAdmin)
        {
            var rental = await FindAsync(id);
            if (!isAdmin && rental.UserId != userId)
                throw new ForbiddenException("Ця поїздка належить іншому користувачу.");
            return rental;
        }

        private async Task<Rental> FindAsync(string id) =>
            await rentals.GetByIdAsync(id)
            ?? throw new NotFoundException($"Оренду з ID={id} не знайдено.");

        private async Task<User> FindUserAsync(string id) =>
            await users.GetByIdAsync(id)
            ?? throw new NotFoundException($"Користувача з ID={id} не знайдено.");

        private async Task<Scooter> FindScooterAsync(string id) =>
            await scooters.GetByIdAsync(id)
            ?? throw new NotFoundException($"Самокат з ID={id} не знайдено.");
    }
}
