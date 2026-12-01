using AutoMapper;
using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using ScooterRental.Api.DTOs;
using ScooterRental.Api.Exceptions;
using ScooterRental.Api.Mapping;
using ScooterRental.Api.Models;
using ScooterRental.Api.Repositories.Interfaces;
using ScooterRental.Api.Services;

namespace ScooterRental.UnitTests
{
    public class RentalServiceTests
    {
        private static readonly DateTime Now = new(2026, 12, 1, 12, 0, 0, DateTimeKind.Utc);

        private readonly Mock<IRentalRepository> _rentals = new();
        private readonly Mock<IUserRepository> _users = new();
        private readonly Mock<IScooterRepository> _scooters = new();
        private readonly User _user = new() { Balance = 200m };
        private readonly Scooter _scooter = new() { BatteryLevel = 90, PricePerMinute = 3m };
        private readonly RentalService _service;

        public RentalServiceTests()
        {
            var mapper = new MapperConfiguration(
                cfg => cfg.AddProfile<MappingProfile>(), NullLoggerFactory.Instance).CreateMapper();

            // Фіксований час робить розрахунки однаковими під час кожного запуску.
            var time = new Mock<TimeProvider>();
            time.Setup(t => t.GetUtcNow()).Returns(new DateTimeOffset(Now));

            _users.Setup(r => r.GetByIdAsync(_user.Id)).ReturnsAsync(_user);
            _scooters.Setup(r => r.GetByIdAsync(_scooter.Id)).ReturnsAsync(_scooter);
            _service = new RentalService(
                _rentals.Object, _users.Object, _scooters.Object, mapper, time.Object);
        }

        private Rental AddActiveRental(double minutesAgo)
        {
            var rental = new Rental
            {
                UserId = _user.Id,
                ScooterId = _scooter.Id,
                StartTime = Now.AddMinutes(-minutesAgo),
                BlockedDeposit = 50m
            };
            _scooter.Status = ScooterStatus.InUse;
            _rentals.Setup(r => r.GetByIdAsync(rental.Id)).ReturnsAsync(rental);
            return rental;
        }

        private Task<RentalResponseDto> StartAsync() =>
            _service.StartRentalAsync(_user.Id, new StartRentalDto { ScooterId = _scooter.Id });

        // ---------- Старт поїздки ----------

        [Theory]
        [InlineData(50, 20)]
        [InlineData(200, 100)]
        public async Task StartRental_ValidData_BlocksDepositAndSaves(int balance, int battery)
        {
            // Arrange
            _user.Balance = balance;
            _scooter.BatteryLevel = battery;

            // Act
            var result = await StartAsync();

            // Assert
            Assert.Equal(RentalStatus.Active, result.Status);
            Assert.Equal(Now, result.StartTime);
            Assert.Equal(50m, result.BlockedDeposit);
            Assert.Equal(balance - 50m, _user.Balance);
            Assert.Equal(ScooterStatus.InUse, _scooter.Status);
            _rentals.Verify(r => r.CreateAsync(It.IsAny<Rental>()), Times.Once);
            _users.Verify(r => r.UpdateAsync(_user), Times.Once);
            _scooters.Verify(r => r.UpdateAsync(_scooter), Times.Once);
        }

        [Theory]
        [InlineData(49, 90, ScooterStatus.Available, "50 грн")]
        [InlineData(200, 19, ScooterStatus.Available, "20%")]
        [InlineData(200, 90, ScooterStatus.InUse, "недоступний")]
        [InlineData(200, 90, ScooterStatus.Maintenance, "недоступний")]
        public async Task StartRental_RuleViolated_ThrowsAndSavesNothing(
            int balance, int battery, ScooterStatus status, string expectedText)
        {
            // Arrange
            _user.Balance = balance;
            _scooter.BatteryLevel = battery;
            _scooter.Status = status;

            // Act
            var ex = await Assert.ThrowsAsync<BusinessRuleException>(StartAsync);

            // Assert
            Assert.Contains(expectedText, ex.Message);
            _rentals.Verify(r => r.CreateAsync(It.IsAny<Rental>()), Times.Never);
            _users.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task StartRental_UserHasActiveRide_ThrowsBusinessRuleException()
        {
            _rentals.Setup(r => r.GetActiveByUserIdAsync(_user.Id)).ReturnsAsync(new Rental());

            var ex = await Assert.ThrowsAsync<BusinessRuleException>(StartAsync);

            Assert.Contains("активну поїздку", ex.Message);
        }

        [Fact]
        public async Task StartRental_UnknownScooter_ThrowsNotFoundException()
        {
            var dto = new StartRentalDto { ScooterId = "missing" };

            await Assert.ThrowsAsync<NotFoundException>(
                () => _service.StartRentalAsync(_user.Id, dto));
        }

        // ---------- Завершення поїздки ----------

        [Theory]
        [InlineData(0, 1, 13)]          // мінімум 1 хвилина: 10 + 1 * 3
        [InlineData(9.5, 10, 40)]       // неповна хвилина округлюється вгору
        [InlineData(60, 60, 190)]       // рівно 60 хвилин: без знижки
        [InlineData(61, 61, 164.05)]    // понад 60 хвилин: знижка 15%
        public async Task FinishRental_ActiveRide_CalculatesCostAndBalance(
            double elapsed, int expectedMinutes, double expectedCost)
        {
            // Arrange
            var rental = AddActiveRental(elapsed);

            // Act
            var result = await _service.FinishRentalAsync(rental.Id, _user.Id, false);

            // Assert
            Assert.Equal(expectedMinutes, result.DurationMinutes);
            Assert.Equal((decimal)expectedCost, result.TotalCost);
            Assert.Equal(200m + 50m - (decimal)expectedCost, _user.Balance);
            Assert.Equal(RentalStatus.Completed, result.Status);
            Assert.Equal(0m, result.BlockedDeposit);
            _rentals.Verify(r => r.UpdateAsync(rental), Times.Once);
        }

        [Theory]
        [InlineData(25, ScooterStatus.Available)]   // залишиться 15%
        [InlineData(24, ScooterStatus.LowBattery)]  // залишиться 14%
        public async Task FinishRental_BatteryBoundary_SetsScooterStatus(
            int battery, ScooterStatus expected)
        {
            _scooter.BatteryLevel = battery;
            var rental = AddActiveRental(10);

            await _service.FinishRentalAsync(rental.Id, _user.Id, false);

            Assert.Equal(expected, _scooter.Status);
        }

        [Fact]
        public async Task FinishRental_CompletedRide_ThrowsBusinessRuleException()
        {
            var rental = AddActiveRental(5);
            rental.Status = RentalStatus.Completed;

            await Assert.ThrowsAsync<BusinessRuleException>(
                () => _service.FinishRentalAsync(rental.Id, _user.Id, false));

            _users.Verify(r => r.UpdateAsync(It.IsAny<User>()), Times.Never);
        }

        [Fact]
        public async Task FinishRental_AnotherUser_ThrowsForbiddenException()
        {
            var rental = AddActiveRental(5);

            await Assert.ThrowsAsync<ForbiddenException>(
                () => _service.FinishRentalAsync(rental.Id, "another-user", false));
        }

        // ---------- Скасування поїздки ----------

        [Fact]
        public async Task CancelRental_ExactlyTwoMinutes_ReturnsDepositAndHidesScooter()
        {
            var rental = AddActiveRental(2);
            var dto = new CancelRentalDto { Reason = "Не працює гальмо" };

            var result = await _service.CancelRentalAsync(rental.Id, _user.Id, false, dto);

            Assert.Equal(RentalStatus.Cancelled, result.Status);
            Assert.Equal("Не працює гальмо", result.CancellationReason);
            Assert.Equal(0m, result.TotalCost);
            Assert.Equal(250m, _user.Balance);
            Assert.Equal(ScooterStatus.Maintenance, _scooter.Status);
        }

        [Fact]
        public async Task CancelRental_AfterTwoMinutes_ThrowsAndKeepsDeposit()
        {
            var rental = AddActiveRental(2.01);

            await Assert.ThrowsAsync<BusinessRuleException>(() =>
                _service.CancelRentalAsync(
                    rental.Id, _user.Id, false, new CancelRentalDto { Reason = "Колесо" }));

            Assert.Equal(200m, _user.Balance);
            Assert.Equal(50m, rental.BlockedDeposit);
            _rentals.Verify(r => r.UpdateAsync(It.IsAny<Rental>()), Times.Never);
        }

        // ---------- Статистика (LINQ) ----------

        [Fact]
        public async Task GetUserStatistics_SeveralRides_ReturnsAggregates()
        {
            _rentals.Setup(r => r.GetByUserIdAsync(_user.Id)).ReturnsAsync(
            [
                new Rental { Status = RentalStatus.Completed, TotalCost = 40m, DurationMinutes = 10 },
                new Rental { Status = RentalStatus.Completed, TotalCost = 100m, DurationMinutes = 30 },
                new Rental { Status = RentalStatus.Cancelled }
            ]);

            var result = await _service.GetUserStatisticsAsync(_user.Id);

            Assert.Equal(3, result.TotalRides);
            Assert.Equal(2, result.CompletedRides);
            Assert.Equal(1, result.CancelledRides);
            Assert.Equal(140m, result.TotalSpent);
            Assert.Equal(70m, result.AverageCost);
            Assert.Equal(30, result.LongestRideMinutes);
            _rentals.Verify(r => r.GetByUserIdAsync(_user.Id), Times.Once);
        }

        [Fact]
        public async Task GetUserStatistics_NoRides_ReturnsZeros()
        {
            _rentals.Setup(r => r.GetByUserIdAsync(_user.Id)).ReturnsAsync([]);

            var result = await _service.GetUserStatisticsAsync(_user.Id);

            Assert.Equal(0, result.TotalRides);
            Assert.Equal(0m, result.AverageCost);
            Assert.Equal(0, result.LongestRideMinutes);
        }

        [Theory]
        [InlineData("")]
        [InlineData("   ")]
        public async Task GetUserStatistics_EmptyId_ThrowsArgumentException(string userId)
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.GetUserStatisticsAsync(userId));

            _rentals.Verify(r => r.GetByUserIdAsync(It.IsAny<string>()), Times.Never);
        }

        [Fact]
        public async Task GetRevenue_Period_IncludesOnlyCompletedRidesInside()
        {
            var expensive = new Rental
            {
                Status = RentalStatus.Completed, EndTime = Now, TotalCost = 90m
            };
            _rentals.Setup(r => r.GetAllAsync()).ReturnsAsync(
            [
                expensive,
                new Rental { Status = RentalStatus.Completed, EndTime = Now.AddDays(-1), TotalCost = 30m },
                new Rental { Status = RentalStatus.Completed, EndTime = Now.AddDays(-9), TotalCost = 500m },
                new Rental { Status = RentalStatus.Cancelled, EndTime = Now }
            ]);

            var result = await _service.GetRevenueAsync(Now.AddDays(-1), Now);

            Assert.Equal(2, result.RidesCount);
            Assert.Equal(120m, result.TotalRevenue);
            Assert.Equal(expensive.Id, result.MostExpensiveRentalId);
        }

        [Fact]
        public async Task GetRevenue_StartAfterEnd_ThrowsArgumentException()
        {
            await Assert.ThrowsAsync<ArgumentException>(
                () => _service.GetRevenueAsync(Now, Now.AddDays(-1)));

            _rentals.Verify(r => r.GetAllAsync(), Times.Never);
        }
    }
}
