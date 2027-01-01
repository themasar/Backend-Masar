using Masar.Assessment.Application.Common.Interfaces;
using Masar.Assessment.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Masar.Assessment.Infrastructure.Data
{
    public sealed class AssessmentDbContext(
     DbContextOptions<AssessmentDbContext> options)
     : DbContext(options), IAssessmentDbContext
    {
        public DbSet<AssessmentAttempt> AssessmentAttempts => Set<AssessmentAttempt>();

        //public DbSet<UserTrackSelection> UserTrackSelections => Set<UserTrackSelection>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.ApplyConfigurationsFromAssembly(
                typeof(AssessmentDbContext).Assembly);

            base.OnModelCreating(modelBuilder);
        }
    }
}
