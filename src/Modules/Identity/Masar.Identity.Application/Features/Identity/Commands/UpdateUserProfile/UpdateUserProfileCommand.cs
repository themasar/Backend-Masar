using Masar.SharedKernel.Results;
using MediatR;

namespace Masar.Identity.Application.Features.Identity.Commands.UpdateUserProfile
{
    public sealed record UpdateUserProfileCommand(
    string FirstName,
    string LastName,
    DateOnly? DateOfBirth
) : IRequest<Result<Updated>>;
}
