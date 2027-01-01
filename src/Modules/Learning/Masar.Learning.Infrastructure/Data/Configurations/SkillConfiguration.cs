using Masar.Learning.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Masar.Learning.Infrastructure.Data.Configurations;

public sealed class SkillConfiguration : IEntityTypeConfiguration<Skill>
{
    public void Configure(EntityTypeBuilder<Skill> builder)
    {
        builder.ToTable("skills");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Name).HasMaxLength(160).IsRequired();
        builder.Property(x => x.Description).HasMaxLength(1500);
        builder.Property(x => x.Order).IsRequired();
        builder.HasOne(x => x.Stage)
            .WithMany(x => x.Skills)
            .HasForeignKey(x => x.StageId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new { x.StageId, x.Order }).IsUnique();
    }
}