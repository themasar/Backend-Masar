using FluentValidation;

namespace Masar.Assessment.Application.AssessmentAttempts.Commands.CreateAssessmentAttempt
{
    public sealed class CreateAssessmentAttemptCommandValidator
    : AbstractValidator<CreateAssessmentAttemptCommand>
    {
        public CreateAssessmentAttemptCommandValidator()
        {
            RuleFor(x => x.AssessmentType)
                .IsInEnum();

            RuleFor(x => x.Answers)
                .Must(x => x.ValueKind is not System.Text.Json.JsonValueKind.Undefined
                    and not System.Text.Json.JsonValueKind.Null)
                .WithMessage("Assessment answers are required.");

            RuleFor(x => x.Result)
                .Must(x => x.ValueKind is not System.Text.Json.JsonValueKind.Undefined
                    and not System.Text.Json.JsonValueKind.Null)
                .WithMessage("Assessment result is required.");
        }
    }
}
