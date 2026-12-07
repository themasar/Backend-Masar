using Masar.SharedKernel.Results;

namespace Masar.Assessment.Domain.Errors
{
    public static class AssessmentAttemptErrors
    {
        public static readonly Error UserProfileIdRequired =
            Error.Validation(
                "AssessmentAttempt.UserProfileId.Required",
                "User profile ID is required.");

        public static readonly Error AssessmentTypeInvalid =
            Error.Validation(
                "AssessmentAttempt.AssessmentType.Invalid",
                "Assessment type is invalid.");

        public static readonly Error AnswersRequired =
            Error.Validation(
                "AssessmentAttempt.Answers.Required",
                "Assessment answers are required.");

        public static readonly Error ResultRequired =
            Error.Validation(
                "AssessmentAttempt.Result.Required",
                "Assessment result is required.");
    }
}
