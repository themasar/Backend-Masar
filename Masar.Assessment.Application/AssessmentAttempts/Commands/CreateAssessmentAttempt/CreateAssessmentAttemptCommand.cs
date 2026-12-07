using Masar.Assessment.Domain.Enums;
using Masar.SharedKernel.Results;
using MediatR;
using System.Text.Json;

namespace Masar.Assessment.Application.AssessmentAttempts.Commands.CreateAssessmentAttempt
{
    public sealed record CreateAssessmentAttemptCommand(
    AssessmentType AssessmentType,
    JsonElement Answers,
    JsonElement Result) : IRequest<Result<Guid>>;
}
