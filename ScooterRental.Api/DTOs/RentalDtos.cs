using ScooterRental.Api.Models;

namespace ScooterRental.Api.DTOs
{
    public class StartRentalDto
    {
        public string ScooterId { get; set; } = "";
    }

    public class CancelRentalDto
    {
        public string Reason { get; set; } = "";
    }

    public class UpdateRentalDto
    {
        public string? CancellationReason { get; set; }
    }

    public class RentalResponseDto
    {
        public string Id { get; set; } = "";
        public string UserId { get; set; } = "";
        public string ScooterId { get; set; } = "";
        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int DurationMinutes { get; set; }
        public decimal TotalCost { get; set; }
        public decimal BlockedDeposit { get; set; }
        public string? CancellationReason { get; set; }
        public RentalStatus Status { get; set; }
    }
}
