using MongoDB.Bson;
using MongoDB.Bson.Serialization.Attributes;

namespace ScooterRental.Api.Models
{
    public class User : IEntity
    {
        [BsonId]
        [BsonRepresentation(BsonType.ObjectId)]
        public string Id { get; set; } = ObjectId.GenerateNewId().ToString();

        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string PhoneNumber { get; set; } = "";

        [BsonRepresentation(BsonType.Decimal128)]
        public decimal Balance { get; set; }

        [BsonRepresentation(BsonType.String)]
        public UserStatus Status { get; set; } = UserStatus.Active;

        [BsonRepresentation(BsonType.String)]
        public UserRole Role { get; set; } = UserRole.User;

        public string PasswordHash { get; set; } = "";
        public string? RefreshTokenHash { get; set; }
        public DateTime? RefreshTokenExpiresAt { get; set; }
    }

    public enum UserStatus
    {
        Active,
        Blocked,
        VIP
    }

    public enum UserRole
    {
        User,
        Admin
    }
}
