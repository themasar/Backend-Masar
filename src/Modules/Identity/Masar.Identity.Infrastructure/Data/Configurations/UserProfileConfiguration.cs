using Masar.Identity.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Masar.Identity.Infrastructure.Data.Configurations
{
    public class UserProfileConfiguration : IEntityTypeConfiguration<UserProfile>
    {
        public void Configure(EntityTypeBuilder<UserProfile> builder)
        {
            builder.ToTable("user_profiles");

            builder.HasKey(user => user.Id);

            builder.Property(user => user.SupabaseUserId)
                .IsRequired();

            builder.HasIndex(user => user.SupabaseUserId)
                .IsUnique();

            builder.Property(user => user.FirstName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(user => user.LastName)
                .HasMaxLength(100)
                .IsRequired();

            builder.Property(user => user.DateOfBirth)
                .HasColumnType("date")
                .IsRequired(false);

            builder.Property(user => user.CreatedAtUtc)
                .IsRequired();

            builder.Property(user => user.CreatedBy)
                .IsRequired(false);

            builder.Property(user => user.LastModifiedUtc)
                .IsRequired(false);

            builder.Property(user => user.LastModifiedBy)
                .IsRequired(false);
        }
    }
}
