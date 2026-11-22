using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Masar.Identity.Infrastructure.Data.Interceptors
{
    public static class Extensions
    {
        public static bool HasChangedOwnedEntities(this EntityEntry entry) =>
            entry.References.Any(reference =>
                reference.TargetEntry?.Metadata.IsOwned() == true &&
                (reference.TargetEntry.State == EntityState.Added ||
                 reference.TargetEntry.State == EntityState.Modified));
    }
}
