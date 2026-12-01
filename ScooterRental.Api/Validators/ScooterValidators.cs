using FluentValidation;
using ScooterRental.Api.DTOs;
using ScooterRental.Api.Models;

namespace ScooterRental.Api.Validators
{
    public class CreateScooterValidator : AbstractValidator<CreateScooterDto>
    {
        public CreateScooterValidator()
        {
            RuleFor(x => x.Model)
                .NotEmpty().WithMessage("Модель самоката обов'язкова!")
                .Length(2, 30).WithMessage("Назва моделі має бути від 2 до 30 символів.");

            RuleFor(x => x.SerialNumber)
                .NotEmpty().WithMessage("Серійний номер обов'язковий!")
                .Matches(@"^[A-Z0-9]{6,12}$")
                .WithMessage("Серійний номер має містити від 6 до 12 великих латинських літер або цифр.");

            RuleFor(x => x.BatteryLevel)
                .InclusiveBetween(0, 100).WithMessage("Рівень заряду має бути від 0% до 100%.");

            RuleFor(x => x.PricePerMinute)
                .GreaterThan(0).WithMessage("Ціна за хвилину має бути більшою за 0.");

            RuleFor(x => x.Latitude)
                .InclusiveBetween(-90, 90).WithMessage("Широта має бути від -90 до 90.");

            RuleFor(x => x.Longitude)
                .InclusiveBetween(-180, 180).WithMessage("Довгота має бути від -180 до 180.");
        }
    }

    public class UpdateScooterValidator : AbstractValidator<UpdateScooterDto>
    {
        public UpdateScooterValidator()
        {
            Include(new CreateScooterValidator());

            RuleFor(x => x.Status)
                .IsInEnum().WithMessage("Некоректний статус самоката.")
                .NotEqual(ScooterStatus.InUse)
                .WithMessage("Статус InUse встановлюється лише під час старту поїздки.");
        }
    }
}
