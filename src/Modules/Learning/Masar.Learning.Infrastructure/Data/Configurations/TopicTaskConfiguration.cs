using Masar.Learning.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace Masar.Learning.Infrastructure.Data.Configurations;

public sealed class TopicTaskConfiguration : IEntityTypeConfiguration<TopicTask>
{
    public void Configure(EntityTypeBuilder<TopicTask> builder)
    {
        builder.ToTable("topic_tasks");
        builder.HasKey(x => x.Id);
        builder.Property(x => x.Type).HasConversion<string>().HasMaxLength(30).IsRequired();
        builder.Property(x => x.Title).HasMaxLength(180).IsRequired();
        builder.Property(x => x.Content).HasColumnType("jsonb").IsRequired();
        builder.Property(x => x.Order).IsRequired();
        builder.HasOne(x => x.Topic)
            .WithMany(x => x.Tasks)
            .HasForeignKey(x => x.TopicId)
            .OnDelete(DeleteBehavior.Cascade);
        builder.HasIndex(x => new { x.TopicId, x.Order }).IsUnique();
    }
}