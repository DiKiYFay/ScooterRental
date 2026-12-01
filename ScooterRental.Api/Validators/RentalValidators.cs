using FluentValidation;
using ScooterRental.Api.DTOs;

namespace ScooterRental.Api.Validators
{
    public class StartRentalValidator : AbstractValidator<StartRentalDto>
    {
        public StartRentalValidator()
        {
            RuleFor(x => x.ScooterId)
                .Matches("^[0-9a-fA-F]{24}$")
                .WithMessage("ID самоката має складатися з 24 шістнадцяткових символів.");
        }
    }

    public class CancelRentalValidator : AbstractValidator<CancelRentalDto>
    {
        public CancelRentalValidator()
        {
            RuleFor(x => x.Reason)
                .NotEmpty().WithMessage("Опишіть несправність самоката.")
                .MaximumLength(200).WithMessage("Опис не може перевищувати 200 символів.");
        }
    }

    public class UpdateRentalValidator : AbstractValidator<UpdateRentalDto>
    {
        public UpdateRentalValidator()
        {
            RuleFor(x => x.CancellationReason)
                .MaximumLength(200).WithMessage("Причина не може перевищувати 200 символів.");
        }
    }
}
