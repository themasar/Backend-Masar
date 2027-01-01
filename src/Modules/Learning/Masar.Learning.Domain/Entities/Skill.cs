using Masar.SharedKernel;

namespace Masar.Learning.Domain.Entities;

public sealed class Skill : AuditableEntity
{
    private readonly List<Topic> _topics = [];

    public Guid StageId { get; private set; }
    public string Name { get; private set; } = null!;
    public string? Description { get; private set; }
    public int Order { get; private set; }

    public Stage Stage { get; private set; } = null!;
    public IReadOnlyCollection<Topic> Topics => _topics.AsReadOnly();

    private Skill() { }

    public Skill(Guid stageId, string name, string? description, int order)
    {
        StageId = stageId;
        Name = name;
        Description = description;
        Order = order;
    }

    public void Update(string name, string? description, int order)
    {
        Name = name;
        Description = description;
        Order = order;
    }
}