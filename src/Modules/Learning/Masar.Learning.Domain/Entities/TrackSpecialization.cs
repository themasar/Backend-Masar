using Masar.SharedKernel;

namespace Masar.Learning.Domain.Entities;

public sealed class TrackSpecialization : AuditableEntity
{
    private readonly List<Stage> _stages = [];

    public string Name { get; private set; } = null!;
    public string Slug { get; private set; } = null!;
    public string? Description { get; private set; }
    public bool IsActive { get; private set; }
    public int DisplayOrder { get; private set; }

    public IReadOnlyCollection<Stage> Stages => _stages.AsReadOnly();

    private TrackSpecialization() { }

    public TrackSpecialization(string name, string slug, string? description, int displayOrder)
    {
        Name = name;
        Slug = slug;
        Description = description;
        DisplayOrder = displayOrder;
        IsActive = true;
    }

    public void UpdateDetails(string name, string slug, string? description, int displayOrder)
    {
        Name = name;
        Slug = slug;
        Description = description;
        DisplayOrder = displayOrder;
    }

    public void SetActive(bool isActive) => IsActive = isActive;
}