using Masar.Assessment.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Masar.Assessment.Infrastructure.Data.Configurations
{
    public sealed class AssessmentAttemptConfiguration
    : IEntityTypeConfiguration<AssessmentAttempt>
    {
        public void Configure(EntityTypeBuilder<AssessmentAttempt> builder)
        {
            builder.ToTable("assessment_attempts");

            builder.HasKey(x => x.Id);

            builder.Property(x => x.UserProfileId)
                .IsRequired();

            builder.Property(x => x.AssessmentType)
                .HasConversion<string>()
                .HasMaxLength(50)
                .IsRequired();

            builder.Property(x => x.Answers)
                .HasColumnType("jsonb")
                .IsRequired();

            builder.Property(x => x.Result)
                .HasColumnType("jsonb")
                .IsRequired();

            builder.HasIndex(x => x.UserProfileId);
            builder.HasIndex(x => new { x.UserProfileId, x.AssessmentType });
        }
    }
}
