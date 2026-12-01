using System.ComponentModel.DataAnnotations;

namespace ScooterRental.Api.DTOs
{
    public class RegisterDto
    {
        [Required(ErrorMessage = "Поле 'FullName' є обов'язковим.")]
        [StringLength(50, MinimumLength = 2, ErrorMessage = "Ім'я має містити від 2 до 50 символів.")]
        public string FullName { get; set; } = "";

        [Required(ErrorMessage = "Поле 'Email' є обов'язковим.")]
        [EmailAddress(ErrorMessage = "Невалідний формат Email.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Поле 'PhoneNumber' є обов'язковим.")]
        [RegularExpression(@"^\+?\d{10,15}$", ErrorMessage = "Номер телефону має відповідати формату +380XXXXXXXXX.")]
        public string PhoneNumber { get; set; } = "";

        [Required(ErrorMessage = "Поле 'Password' є обов'язковим.")]
        [StringLength(64, MinimumLength = 8, ErrorMessage = "Пароль має містити від 8 до 64 символів.")]
        public string Password { get; set; } = "";
    }

    public class LoginDto
    {
        [Required(ErrorMessage = "Поле 'Email' є обов'язковим.")]
        [EmailAddress(ErrorMessage = "Невалідний формат Email.")]
        public string Email { get; set; } = "";

        [Required(ErrorMessage = "Поле 'Password' є обов'язковим.")]
        public string Password { get; set; } = "";
    }

    public class RefreshTokenDto
    {
        [Required(ErrorMessage = "Поле 'RefreshToken' є обов'язковим.")]
        public string RefreshToken { get; set; } = "";
    }

    public class TokenResponseDto
    {
        public string AccessToken { get; set; } = "";
        public string RefreshToken { get; set; } = "";
        public DateTime AccessTokenExpiresAt { get; set; }
    }
}
