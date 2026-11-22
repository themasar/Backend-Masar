using Masar.Identity.Application.Features.Identity.Dtos;
using Masar.Identity.Domain.Entities;

namespace Masar.Identity.Application.Features.Identity.Mappers
{
    public static class UserProfileMapper
    {
        public static UserProfileDto ToDto(this UserProfile userProfile)
        {
            return new UserProfileDto
            {
                UserProfileId = userProfile.Id,
                FirstName = userProfile.FirstName,
                LastName = userProfile.LastName,
                DateOfBirth = userProfile.DateOfBirth
            };
        }
    }
}
