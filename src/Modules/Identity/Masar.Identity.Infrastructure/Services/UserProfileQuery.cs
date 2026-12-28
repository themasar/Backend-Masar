using Masar.Identity.Application.Common.Interfaces;
using Masar.SharedKernel.Abstractions.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace Masar.Identity.Infrastructure.Services
{
    public sealed class UserProfileQuery(
    IIdentityDbContext context) : IUserProfileQuery
    {
        public async Task<Guid?> GetUserProfileIdAsync(
            Guid supabaseUserId,
            CancellationToken cancellationToken)
        {
            return await context.UserProfiles
                .AsNoTracking()
                .Where(x => x.SupabaseUserId == supabaseUserId)
                .Select(x => (Guid?)x.Id)
                .FirstOrDefaultAsync(cancellationToken);
        }
    }
}
