using Masar.Identity.Application.Common.Interfaces;
using Masar.Identity.Domain.Entities;
using Masar.SharedKernel;
using MediatR;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.ChangeTracking;

namespace Masar.Identity.Infrastructure.Data
{
    public class IdentityDbContext(
    DbContextOptions<IdentityDbContext> options,
    IMediator mediator)
    : DbContext(options), IIdentityDbContext
    {
        public DbSet<UserProfile> UserProfiles => Set<UserProfile>();

        public override async Task<int> SaveChangesAsync(
            CancellationToken cancellationToken = default)
        {
            await DispatchDomainEventsAsync(cancellationToken);

            return await base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder builder)
        {
            base.OnModelCreating(builder);

            builder.ApplyConfigurationsFromAssembly(
                typeof(IdentityDbContext).Assembly);
        }

        private async Task DispatchDomainEventsAsync(
            CancellationToken cancellationToken)
        {
            var domainEntities = ChangeTracker.Entries()
                .Where(entry =>
                    entry.Entity is Entity entity &&
                    entity.DomainEvents.Count != 0)
                .Select(entry => (Entity)entry.Entity)
                .ToList();

            var domainEvents = domainEntities
                .SelectMany(entity => entity.DomainEvents)
                .ToList();

            foreach (var domainEvent in domainEvents)
            {
                await mediator.Publish(domainEvent, cancellationToken);
            }

            foreach (var entity in domainEntities)
            {
                entity.ClearDomainEvents();
            }
        }
    }
}
