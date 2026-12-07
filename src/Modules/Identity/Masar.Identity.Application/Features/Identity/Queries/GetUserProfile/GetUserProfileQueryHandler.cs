using Masar.Identity.Application.Common.Interfaces;
using Masar.Identity.Application.Features.Identity.Dtos;
using Masar.Identity.Application.Features.Identity.Mappers;
using Masar.SharedKernel.Abstractions.Interfaces;
using Masar.SharedKernel.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Masar.Identity.Application.Features.Identity.Queries.GetUserProfile
{
    public sealed class GetUserProfileQueryHandler(
    ILogger<GetUserProfileQueryHandler> logger,
    IIdentityDbContext context,
    IUser user)
    : IRequestHandler<GetUserProfileQuery, Result<UserProfileDto>>
    {
        private readonly ILogger<GetUserProfileQueryHandler> _logger = logger;
        private readonly IIdentityDbContext _context = context;
        private readonly IUser _user = user;

        public async Task<Result<UserProfileDto>> Handle(
            GetUserProfileQuery query,
            CancellationToken ct)
        {
            var supabaseUserId = _user.Id;

            if (supabaseUserId is null)
            {
                return Error.Unauthorized(
                    "Identity.User.Unauthorized",
                    "User is not authenticated.");
            }

            var userProfile = await _context.UserProfiles
                .AsNoTracking()
                .FirstOrDefaultAsync(
                    profile => profile.SupabaseUserId == supabaseUserId.Value,
                    ct);

            if (userProfile is null)
            {
                _logger.LogWarning(
                    "User profile for Supabase user {SupabaseUserId} was not found.",
                    supabaseUserId);

                return Error.NotFound(
                    code: "UserProfile.NotFound",
                    description: "User profile was not found.");
            }

            return userProfile.ToDto();
        }
    }
}
