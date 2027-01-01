using Masar.SharedKernel;

namespace Masar.Learning.Domain.Entities;

public sealed class Topic : AuditableEntity
{
    private readonly List<TopicTask> _tasks = [];

    public Guid SkillId { get; private set; }
    public string Title { get; private set; } = null!;
    public string? Description { get; private set; }
    public int Order { get; private set; }

    public Skill Skill { get; private set; } = null!;
    public IReadOnlyCollection<TopicTask> Tasks => _tasks.AsReadOnly();

    private Topic() { }

    public Topic(Guid skillId, string title, string? description, int order)
    {
        SkillId = skillId;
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