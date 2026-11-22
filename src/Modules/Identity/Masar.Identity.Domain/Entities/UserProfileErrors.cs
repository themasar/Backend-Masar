using Masar.SharedKernel.Results;

namespace Masar.Identity.Domain.Entities
{
    public static class UserProfileErrors
    {
        public static readonly Error SupabaseUserIdRequired =
            Error.Validation(
                "UserProfile.SupabaseUserId.Required",
                "Supabase User ID is required.");

        public static readonly Error FirstNameRequired =
            Error.Validation(
                "UserProfile.FirstName.Required",
                "First name is required.");

        public static readonly Error LastNameRequired =
            Error.Validation(
                "UserProfile.LastName.Required",
                "Last name is required.");

        public static readonly Error DateOfBirthInvalid =
            Error.Validation(
                "UserProfile.DateOfBirth.Invalid",
                "Date of birth cannot be in the future.");

        public static readonly Error UserProfileAlreadyExists =
            Error.Conflict(
                "UserProfile.AlreadyExists",
                "User profile already exists.");

        public static readonly Error UserProfileNotFound =
            Error.NotFound(
                "UserProfile.NotFound",
                "User profile was not found.");
    }
}
