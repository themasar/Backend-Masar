using Masar.SharedKernel;
using Masar.SharedKernel.Results;

namespace Masar.Identity.Domain.Entities
{
    public class UserProfile : AuditableEntity
    { 

        public Guid SupabaseUserId { get; private set; }

        public string FirstName { get; private set; } = string.Empty;

        public string LastName { get; private set; } = string.Empty;

        public DateOnly? DateOfBirth { get; private set; }

        private UserProfile()
        {
        }

        private UserProfile(
         Guid supabaseUserId,
         string firstName,
         string lastName,
         DateOnly? dateOfBirth)
        {
            SupabaseUserId = supabaseUserId;
            FirstName = firstName;
            LastName = lastName;
            DateOfBirth = dateOfBirth;
        }

        public static Result<UserProfile> Create(
        Guid supabaseUserId,
        string firstName,
        string lastName,
        DateOnly? dateOfBirth)
        {
            if (supabaseUserId == Guid.Empty)
                return UserProfileErrors.SupabaseUserIdRequired;

            if (string.IsNullOrWhiteSpace(firstName))
                return UserProfileErrors.FirstNameRequired;

            if (string.IsNullOrWhiteSpace(lastName))
                return UserProfileErrors.LastNameRequired;

            if (dateOfBirth > DateOnly.FromDateTime(DateTime.UtcNow))
                return UserProfileErrors.DateOfBirthInvalid;

            var userProfile = new UserProfile(
                supabaseUserId,
                firstName.Trim(),
                lastName.Trim(),
                dateOfBirth);

            return userProfile;
        }
        public Result<Updated> UpdateProfile(string firstName, string lastName, DateOnly? dateOfBirth)
        {
            if (string.IsNullOrWhiteSpace(firstName))
                return UserProfileErrors.FirstNameRequired;

            if (string.IsNullOrWhiteSpace(lastName))
                return UserProfileErrors.LastNameRequired;

            if (dateOfBirth > DateOnly.FromDateTime(DateTime.UtcNow))
                return UserProfileErrors.DateOfBirthInvalid;

            FirstName = firstName.Trim();
            LastName = lastName.Trim();
            DateOfBirth = dateOfBirth;

            return Result.Updated;
        }
    }
}
