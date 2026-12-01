using System.ComponentModel.DataAnnotations;
using ScooterRental.Api.Models;

namespace ScooterRental.Api.DTOs
{
    public class CreateUserDto : RegisterDto
    {
        [EnumDataType(typeof(UserRole), ErrorMessage = "Некоректна роль.")]
        public UserRole Role { get; set; } = UserRole.User;
    }

    public class UpdateUserDto
    {
        [Required(ErrorMessage = "Поле 'FullName' є обов'язковим.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Ім'я має містити від 2 до 50 символів.")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Поле 'PhoneNumber' є обов'язковим.")]
        [RegularExpression(@"^\+?\d{10,15}$", ErrorMessage = "Номер телефону має відповідати формату +380XXXXXXXXX.")]
        public string PhoneNumber { get; set; } = "";

        [EnumDataType(typeof(UserStatus), ErrorMessage = "Некоректний статус користувача.")]
        public UserStatus Status { get; set; }
    }

    public class TopUpDto
    {
        [Range(1, 10000, ErrorMessage = "Сума поповнення має бути від 1 до 10000 грн.")]
        public decimal Amount { get; set; }
    }

    public class UserResponseDto
    {
        public string Id { get; set; } = "";
        public string FullName { get; set; } = "";
        public string Email { get; set; } = "";
        public string PhoneNumber { get; set; } = "";
        public decimal Balance { get; set; }
        public UserStatus Status { get; set; }
        public UserRole Role { get; set; }
    }
}
