using Masar.Learning.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Masar.Learning.Application.Common.Interfaces;

public interface ILearningDbContext
{
    DbSet<TrackSpecialization> TrackSpecializations { get; }
    DbSet<Stage> Stages { get; }
    DbSet<Skill> Skills { get; }
    DbSet<Topic> Topics { get; }
    DbSet<TopicTask> TopicTasks { get; }

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}