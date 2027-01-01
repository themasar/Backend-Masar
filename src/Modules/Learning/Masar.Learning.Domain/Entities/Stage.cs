using Masar.SharedKernel;

namespace Masar.Learning.Domain.Entities;

public sealed class Stage : AuditableEntity
{
    private readonly List<Skill> _skills = [];

    public Guid TrackSpecializationId { get; private set; }
    public string Title { get; private set; } = null!;
    public string? Description { get; private set; }
    public int Order { get; private set; }

    public TrackSpecialization TrackSpecialization { get; private set; } = null!;
    public IReadOnlyCollection<Skill> Skills => _skills.AsReadOnly();

    private Stage() { }

    public Stage(Guid trackSpecializationId, string title, string? description, int order)
    {
        TrackSpecializationId = trackSpecializationId;
        Title = title;
        Description = description;
        Order = order;
    }

    public void Update(string title, string? description, int order)
    {
        Title = title;
        Description = description;
        Order = order;
    }
}