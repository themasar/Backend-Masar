namespace Masar.Identity.Application.Features.Identity.Dtos
{
    public class UserProfileDto
    {
        public Guid UserProfileId { get; set; }
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public DateOnly? DateOfBirth { get; set; }
    }
}
