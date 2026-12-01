namespace ScooterRental.Api.DTOs
{
    public class UserStatisticsDto
    {
        public int TotalRides { get; set; }
        public int CompletedRides { get; set; }
        public int CancelledRides { get; set; }
        public decimal TotalSpent { get; set; }
        public decimal AverageCost { get; set; }
        public int LongestRideMinutes { get; set; }
    }

    public class RevenueDto
    {
        public int RidesCount { get; set; }
        public decimal TotalRevenue { get; set; }
        public string? MostExpensiveRentalId { get; set; }
    }
}
