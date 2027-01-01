using Masar.Assessment.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace Masar.Assessment.Application.Common.Interfaces
{
    public interface IAssessmentDbContext
    {
        DbSet<AssessmentAttempt> AssessmentAttempts { get; }
        //DbSet<UserTrackSelection> UserTrackSelections { get; }

        Task<int> SaveChangesAsync(CancellationToken cancellationToken);
    }
}
