using Masar.Identity.Application.Features.Identity.Dtos;
using Masar.SharedKernel.Results;
using MediatR;

namespace Masar.Identity.Application.Features.Identity.Commands.CreateUserProfile
{
    public sealed record CreateUserProfileCommand(
    string FirstName,
    string LastName,
    DateOnly? DateOfBirth
) : IRequest<Result<UserProfileDto>>;
}
