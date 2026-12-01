using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ScooterRental.Api.Models
{
    public class Rental : IEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

        [BsonRepresentation(BsonType.ObjectId)]
        public string UserId { get; set; } = "";

        [BsonRepresentation(BsonType.ObjectId)]
        public string ScooterId { get; set; } = "";

        public DateTime StartTime { get; set; }
        public DateTime? EndTime { get; set; }
        public int DurationMinutes { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal TotalCost { get; set; }

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal BlockedDeposit { get; set; }

        public string? CancellationReason { get; set; }

        [BsonRepresentation(BsonType.String)]
        public RentalStatus Status { get; set; } = RentalStatus.Active;
    }

    public enum RentalStatus
    {
        Active,
        Completed,
        Cancelled
    }
}
