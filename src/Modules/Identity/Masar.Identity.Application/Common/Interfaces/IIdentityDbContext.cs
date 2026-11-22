using Masar.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Masar.Identity.Application.Common.Interfaces
{
    public interface IIdentityDbContext
    {
        DbSet<UserProfile> UserProfiles { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
