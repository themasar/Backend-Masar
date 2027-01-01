using Masar.Assessment.Domain.Errors;
using Masar.SharedKernel;
using Masar.SharedKernel.Results;

namespace Masar.Assessment.Domain.Entities
{
    public sealed class UserTrackSelection : AuditableEntity
    {
        public Guid UserProfileId { get; private set; }
        public Guid TrackSpecializationId { get; private set; }
        public Guid PersonalityAssessmentAttemptId { get; private set; }
        public bool IsCurrent { get; private set; } = true;

        private UserTrackSelection() { }

        private UserTrackSelection(
            Guid userProfileId,
            Guid trackSpecializationId,
            Guid personalityAssessmentAttemptId)
        {
            UserProfileId = userProfileId;
            TrackSpecializationId = trackSpecializationId;
            PersonalityAssessmentAttemptId = personalityAssessmentAttemptId;
        }

        public void MarkAsReplaced()
        {
            IsCurrent = false;
        }

        public static Result<UserTrackSelection> Create(
            Guid userProfileId,
            Guid trackSpecializationId,
            Guid personalityAssessmentAttemptId)
        {
            if (userProfileId == Guid.Empty)
                return UserTrackSelectionErrors.UserProfileIdRequired;

            if (trackSpecializationId == Guid.Empty)
                return UserTrackSelectionErrors.TrackSpecializationIdRequired;

            if (personalityAssessmentAttemptId == Guid.Empty)
                return UserTrackSelectionErrors.PersonalityAssessmentAttemptIdRequired;

            var userTrackSelection = new UserTrackSelection(
                userProfileId,
                trackSpecializationId,
                personalityAssessmentAttemptId);

            return userTrackSelection;
        }
    }
}
