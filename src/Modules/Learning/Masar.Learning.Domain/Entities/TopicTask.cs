using System.Text.Json;
using Masar.Learning.Domain.Enums;
using Masar.SharedKernel;

namespace Masar.Learning.Domain.Entities;

public sealed class TopicTask : AuditableEntity
{
    public Guid TopicId { get; private set; }
    public TopicTaskType Type { get; private set; }
    public string Title { get; private set; } = null!;
    public JsonElement Content { get; private set; }
    public int Order { get; private set; }

    public Topic Topic { get; private set; } = null!;

    private TopicTask() { }

    public TopicTask(Guid topicId, TopicTaskType type, string title, JsonElement content, int order)
    {
        TopicId = topicId;
        Type = type;
        Title = title;
        Content = content.Clone();
        Order = order;
    }

    public void Update(TopicTaskType type, string title, JsonElement content, int order)
    {
        Type = type;
        Title = title;
        Content = content.Clone();
        Order = order;
    }
}