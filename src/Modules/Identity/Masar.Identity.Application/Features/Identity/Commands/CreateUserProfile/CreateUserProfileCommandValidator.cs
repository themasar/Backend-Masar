using FluentValidation;

namespace Masar.Identity.Application.Features.Identity.Commands.CreateUserProfile
{
    public sealed class CreateUserProfileCommandValidator
    : AbstractValidator<CreateUserProfileCommand>
    {
        public CreateUserProfileCommandValidator()
        {
            RuleFor(x => x.FirstName)
                .NotEmpty().WithMessage("First name is required.")
                .MaximumLength(100);

            RuleFor(x => x.LastName)
                .NotEmpty().WithMessage("Last name is required.")
                .MaximumLength(100);

            RuleFor(x => x.DateOfBirth)
                .Must(dateOfBirth =>
                    !dateOfBirth.HasValue ||
                    dateOfBirth.Value <= DateOnly.FromDateTime(DateTime.UtcNow))
                .WithMessage("Date of birth cannot be in the future.");
        }
    }
}
