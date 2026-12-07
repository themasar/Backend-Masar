using Masar.Identity.Application.Common.Interfaces;
using Masar.Identity.Domain.Entities;
using Masar.SharedKernel.Abstractions.Interfaces;
using Masar.SharedKernel.Results;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;

namespace Masar.Identity.Application.Features.Identity.Commands.UpdateUserProfile
{
    public sealed class UpdateUserProfileCommandHandler(
    ILogger<UpdateUserProfileCommandHandler> logger,
    IIdentityDbContext context,
    IUser user)
    : IRequestHandler<UpdateUserProfileCommand, Result<Updated>>
    {
        private readonly ILogger<UpdateUserProfileCommandHandler> _logger = logger;
        private readonly IIdentityDbContext _context = context;
        private readonly IUser _user = user;

        public async Task<Result<Updated>> Handle(
            UpdateUserProfileCommand command,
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
                .FirstOrDefaultAsync(
                    profile => profile.SupabaseUserId == supabaseUserId.Value,
                    ct);

            if (userProfile is null)
            {
                _logger.LogWarning(
                    "User profile for Supabase user {SupabaseUserId} was not found for update.",
                    supabaseUserId);

                return UserProfileErrors.UserProfileNotFound;
            }

            var updateResult = userProfile.UpdateProfile(
                command.FirstName,
                command.LastName,
                command.DateOfBirth);

            if (!updateResult.IsSuccess)
            {
                return updateResult.Errors!;
            }

            await _context.SaveChangesAsync(ct);

            _logger.LogInformation(
                "User profile {UserProfileId} updated successfully.",
                userProfile.Id);

            return Result.Updated;
        }
    }
}
