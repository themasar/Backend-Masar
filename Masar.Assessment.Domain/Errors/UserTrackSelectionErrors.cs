using Masar.SharedKernel.Results;

namespace Masar.Assessment.Domain.Errors
{
    public static class UserTrackSelectionErrors
    {
        public static readonly Error UserProfileIdRequired =
            Error.Validation(
                "UserTrackSelection.UserProfileId.Required",
                "User profile ID is required.");

        public static readonly Error TrackSpecializationIdRequired =
            Error.Validation(
                "UserTrackSelection.TrackSpecializationId.Required",
                "Track specialization ID is required.");

        public static readonly Error PersonalityAssessmentAttemptIdRequired =
            Error.Validation(
                "UserTrackSelection.PersonalityAssessmentAttemptId.Required",
                "Personality assessment attempt ID is required.");
    }
}
