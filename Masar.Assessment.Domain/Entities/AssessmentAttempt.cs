using Masar.Assessment.Domain.Enums;
using Masar.Assessment.Domain.Errors;
using Masar.SharedKernel;
using Masar.SharedKernel.Results;
using System.Text.Json;

namespace Masar.Assessment.Domain.Entities
{
    public sealed class AssessmentAttempt : AuditableEntity
    {
        public Guid UserProfileId { get; private set; }
        public AssessmentType AssessmentType { get; private set; }
        public JsonElement Answers { get; private set; }
        public JsonElement Result { get; private set; }

        private AssessmentAttempt() { }

        private AssessmentAttempt(
            Guid userProfileId,
            AssessmentType assessmentType,
            JsonElement answers,
            JsonElement result)
        {
            UserProfileId = userProfileId;
            AssessmentType = assessmentType;
            Answers = answers;
            Result = result;
        }

        public static Result<AssessmentAttempt> Create(
            Guid userProfileId,
            AssessmentType assessmentType,
            JsonElement answers,
            JsonElement result)
        {
            if (userProfileId == Guid.Empty)
                return AssessmentAttemptErrors.UserProfileIdRequired;

            if (!Enum.IsDefined(assessmentType))
                return AssessmentAttemptErrors.AssessmentTypeInvalid;

            if (answers.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null)
                return AssessmentAttemptErrors.AnswersRequired;

            if (result.ValueKind is JsonValueKind.Undefined or JsonValueKind.Null)
                return AssessmentAttemptErrors.ResultRequired;

            var assessmentAttempt = new AssessmentAttempt(
                userProfileId,
                assessmentType,
                answers.Clone(),
                result.Clone());

            return assessmentAttempt;
        }
    }
}
