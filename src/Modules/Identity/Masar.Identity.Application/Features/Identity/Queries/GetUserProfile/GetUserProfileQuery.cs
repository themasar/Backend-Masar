using Masar.Identity.Application.Features.Identity.Dtos;
using Masar.SharedKernel.Results;
using MediatR;

namespace Masar.Identity.Application.Features.Identity.Queries.GetUserProfile
{
    public sealed record GetUserProfileQuery
        : IRequest<Result<UserProfileDto>>;
}
