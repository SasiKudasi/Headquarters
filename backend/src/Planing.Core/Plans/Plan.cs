using Core.Shared.Entities;
using Core.Shared.ResultModels;
using Planing.Core.Tags;
using Planing.Core.Enums;
using Planing.Core.Goals;

namespace Planing.Core.Plans;

public class Plan : Entity<Guid>
{
    public const int PlanNameLength = 100;
    public const int PlanDescriptionLength = 500;

    private readonly List<PlanItem> _items = [];

    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    public IReadOnlyList<PlanItem> Items => _items.AsReadOnly();
    private readonly List<Tag> _tags = [];
    public IReadOnlyList<Tag> Tags => _tags.AsReadOnly();
    public Guid? GoalId { get; private set; }
    public Goal? Goal { get; private set; }
    public Status Status { get; private set; }

    public DateTime CreatedAt { get; private set; }
    public DateTime? Deadline { get; private set; }


    private Plan()
    {
    }

    public static Plan Create(string name, string? description, IEnumerable<Tag> tags, Status status, DateTime? deadline)
    {
        var plan = new Plan
        {
            Id = Guid.NewGuid(),
            Status = status,
            CreatedAt = DateTime.UtcNow
        };

        plan.UpdateName(name);
        if (!plan.IsValid)
        {
            return plan;
        }

        plan.UpdateDescription(description);
        if (!plan.IsValid)
        {
            return plan;
        }

        plan.UpdateTags(tags);
        if (plan.IsValid)
        {
            plan.UpdateDeadline(deadline);
        }

        return plan;
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > PlanNameLength)
        {
            SetError(new ErrorModel(ErrorType.ValidationError, "Invalid plan name"));
            return;
        }
        Name = name;
    }

    public void UpdateDescription(string? description)
    {
        description ??= string.Empty;
        if (description.Length > PlanDescriptionLength)
        {
            SetError(new ErrorModel(ErrorType.ValidationError, "Invalid description"));
            return;
        }
        Description = description;
    }

    public void UpdateTags(IEnumerable<Tag> tags)
    {
        ArgumentNullException.ThrowIfNull(tags);
        var selected = new List<Tag>();
        var ids = new HashSet<Guid>();
        foreach (var tag in tags)
        {
            if (tag is null || !tag.IsValid)
            {
                SetError(tag?.Error ?? new ErrorModel(ErrorType.ValidationError, "Invalid tag"));
                return;
            }

            if (ids.Add(tag.Id))
            {
                selected.Add(tag);
            }
        }

        _tags.Clear();
        _tags.AddRange(selected);
    }

    internal void AttachToGoal(Goal goal)
    {
        Goal = goal;
        GoalId = goal.Id;
    }

    internal void DetachFromGoal()
    {
        Goal = null;
        GoalId = null;
    }

    public void UpdateStatus(Status status)
    {
        Status = status;
    }

    public void UpdateDeadline(DateTime? deadline)
    {
        if (deadline is not null && DateTime.UtcNow >= deadline)
        {
            SetError(new ErrorModel(ErrorType.ValidationError, "Invalid deadline"));
            return;
        }
        Deadline = deadline;
    }

    public PlanItem AddPlanItem(string name)
    {
        PlanItem item = PlanItem.Create(name, this);
        if (item.Error is { } error)
        {
            SetError(error);
            return item;
        }

        _items.Add(item);
        return item;
    }

    public void RemovePlanItem(PlanItem planItem)
    {
        if (planItem is null)
        {
            SetError(new ErrorModel(ErrorType.ValidationError, "Plan item is null"));
            return;
        }
        _items.RemoveAll(item => item.Id == planItem.Id);
    }


}
