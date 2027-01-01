using Masar.Assessment.Application.Common.Interfaces;
using Masar.Assessment.Domain.Entities;
using Masar.SharedKernel.Abstractions.Interfaces;
using Masar.SharedKernel.Results;
using MediatR;

namespace Masar.Assessment.Application.AssessmentAttempts.Commands.CreateAssessmentAttempt
{
    public sealed class CreateAssessmentAttemptCommandHandler(
    IAssessmentDbContext context,
    IUser user,
    IUserProfileQuery userProfileQuery)
    : IRequestHandler<CreateAssessmentAttemptCommand, Result<Guid>>
    {
        public async Task<Result<Guid>> Handle(
            CreateAssessmentAttemptCommand request,
            CancellationToken cancellationToken)
        {
            if (user.Id is null)
                return Error.Unauthorized();

            var userProfileId = await userProfileQuery.GetUserProfileIdAsync(
                user.Id.Value,
                cancellationToken);

            if (userProfileId is null)
                return Error.NotFound(
                    "UserProfile.NotFound",
                    "User profile was not found.");

            var assessmentAttempt = AssessmentAttempt.Create(
                userProfileId.Value,
                request.AssessmentType,
                request.Answers,
                request.Result);

            if (!assessmentAttempt.IsSuccess)
                return assessmentAttempt.Errors!;

            context.AssessmentAttempts.Add(assessmentAttempt.Value);

            await context.SaveChangesAsync(cancellationToken);

            return assessmentAttempt.Value.Id;
        }
    }
}
