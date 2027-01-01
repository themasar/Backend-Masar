using Masar.Learning.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Masar.Learning.Infrastructure.Data.Configurations;

public sealed class StageConfiguration : IEntityTypeConfiguration<Stage>
{
    public void Configure(EntityTypeBuilder<Stage> builder)
    {
        builder.ToTable("stages");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Title).HasMaxLength(160).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(1500);
        builder.Property(x => x.Order).IsRequired();
        builder.HasOne(x => x.TrackSpecialization)
            .WithMany(x => x.Stages)
            .HasForeignKey(x => x.TrackSpecializationId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new { x.TrackSpecializationId, x.Order }).IsUnique();
    }
}