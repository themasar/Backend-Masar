using Masar.Identity.Application.Common.Interfaces;
using Masar.Identity.Application.Features.Identity.Dtos;
using Masar.Identity.Domain.Entities;
using Masar.SharedKernel.Results;
using MediatR;
using Microsoft.Extensions.Logging;
using Microsoft.EntityFrameworkCore;

namespace Masar.Identity.Application.Features.Identity.Commands.CreateUserProfile
{
    public sealed class CreateUserProfileCommandHandler(
    ILogger<CreateUserProfileCommandHandler> logger,
    IIdentityDbContext context,
    IUser user)
    : IRequestHandler<CreateUserProfileCommand, Result<UserProfileDto>>
    {
        private readonly ILogger<CreateUserProfileCommandHandler> _logger = logger;
        private readonly IIdentityDbContext _context = context;
        private readonly IUser _user = user;

        public async Task<Result<UserProfileDto>> Handle(
            CreateUserProfileCommand command,
            CancellationToken ct)
        {
            var supabaseUserId = _user.Id;

            if (supabaseUserId is null)
            {
                return Error.Unauthorized(
                    "Identity.User.Unauthorized",
                    "User is not authenticated.");
            }

            var exists = await _context.UserProfiles.AnyAsync(
                profile => profile.SupabaseUserId == supabaseUserId.Value,
                ct);

            if (exists)
            {
                _logger.LogWarning(
                    "User profile creation aborted. Profile already exists.");

                return UserProfileErrors.UserProfileAlreadyExists;
            }

            var createResult = UserProfile.Create(
                supabaseUserId.Value,
                command.FirstName,
                command.LastName,
                command.DateOfBirth);

            if (!createResult.IsSuccess)
            {
                return createResult.Errors!;
            }

            var userProfile = createResult.Value;

            _context.UserProfiles.Add(userProfile);

            await _context.SaveChangesAsync(ct);

            _logger.LogInformation(
                "User profile created successfully. Id: {UserProfileId}",
                userProfile.Id);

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
