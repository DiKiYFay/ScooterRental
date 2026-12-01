using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ScooterRental.Api.Models
{
    public class Scooter : IEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

        public string Model { get; set; } = "";
        public string SerialNumber { get; set; } = "";
        public int BatteryLevel { get; set; } = 100;

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal PricePerMinute { get; set; } = 3.5m;

        [BsonRepresentation(BsonType.String)]
        public ScooterStatus Status { get; set; } = ScooterStatus.Available;

        public double Latitude { get; set; }
        public double Longitude { get; set; }
    }

    public enum ScooterStatus
    {
        Available,
        InUse,
        Maintenance,
        LowBattery
    }
}
