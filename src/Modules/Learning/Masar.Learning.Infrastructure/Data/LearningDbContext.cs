using Masar.Learning.Application.Common.Interfaces;
using Masar.Learning.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Masar.Learning.Infrastructure.Data;

public sealed class LearningDbContext(
    DbContextOptions<LearningDbContext> options)
    : DbContext(options), ILearningDbContext
{
    public DbSet<TrackSpecialization> TrackSpecializations => Set<TrackSpecialization>();
    public DbSet<Stage> Stages => Set<Stage>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<Topic> Topics => Set<Topic>();
    public DbSet<TopicTask> TopicTasks => Set<TopicTask>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(LearningDbContext).Assembly);
        base.OnModelCreating(modelBuilder);
    }
}