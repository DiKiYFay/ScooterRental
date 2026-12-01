using ScooterRental.Api.Models;

namespace ScooterRental.Api.DTOs
{
    public class CreateScooterDto
    {
        public string Model { get; set; } = "";
        public string SerialNumber { get; set; } = "";
        public int BatteryLevel { get; set; } = 100;
        public decimal PricePerMinute { get; set; } = 3.5m;
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }

    public class UpdateScooterDto : CreateScooterDto
    {
        public ScooterStatus Status { get; set; }
    }

    public class ScooterResponseDto
    {
        public string Id { get; set; } = "";
        public string Model { get; set; } = "";
        public string SerialNumber { get; set; } = "";
        public int BatteryLevel { get; set; }
        public decimal PricePerMinute { get; set; }
        public ScooterStatus Status { get; set; }
        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }
}
