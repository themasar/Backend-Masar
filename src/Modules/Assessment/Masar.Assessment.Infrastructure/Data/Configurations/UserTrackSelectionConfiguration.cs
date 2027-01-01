using Masar.Assessment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Masar.Assessment.Infrastructure.Data.Configurations
{
    public sealed class UserTrackSelectionConfiguration
        : IEntityTypeConfiguration<UserTrackSelection>
    {
        public void Configure(EntityTypeBuilder<UserTrackSelection> builder)
        {
            builder.ToTable("user_track_selections");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.UserProfileId)
                .IsRequired();

            builder.Property(x => x.TrackSpecializationId)
                .IsRequired();

            builder.Property(x => x.PersonalityAssessmentAttemptId)
                .IsRequired();

            // A user has one current track selection.
            builder.HasIndex(x => x.UserProfileId)
                .IsUnique();

            builder.HasIndex(x => x.TrackSpecializationId);

            builder.HasIndex(x => x.PersonalityAssessmentAttemptId);

            // Keep the assessment reference inside the Assessment module.
            builder.HasOne<AssessmentAttempt>()
                .WithMany()
                .HasForeignKey(x => x.PersonalityAssessmentAttemptId)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
