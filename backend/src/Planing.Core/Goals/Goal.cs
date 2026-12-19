using Core.Shared.Entities;
using Core.Shared.ResultModels;
using Planing.Core.Tags;
using Planing.Core.Enums;
using Planing.Core.Plans;

namespace Planing.Core.Goals;

public class Goal : Entity<Guid>
{
    public const int GoalNameLength = 100;
    public const int GoalDescriptionLength = 500;

    private readonly List<Plan> _plans = [];

    public string Name { get; private set; } = string.Empty;
    public string Description { get; private set; } = string.Empty;
    private readonly List<Tag> _tags = [];
    public IReadOnlyList<Tag> Tags => _tags.AsReadOnly();
    public IReadOnlyList<Plan> Plans => _plans.AsReadOnly();
    public DateTime CreatedAt { get; private set; }
    public DateTime? Deadline { get; private set; }
    public Status Status { get; private set; }
    private Goal()
    {
    }

    public static Goal Create(string name, string? description, IEnumerable<Tag> tags, DateTime? deadline)
    {
        var goal = new Goal
        {
            Id = Guid.NewGuid(),
            CreatedAt = DateTime.UtcNow
        };

        goal.UpdateName(name);
        if (!goal.IsValid)
        {
            return goal;
        }

        goal.UpdateDescription(description);
        if (!goal.IsValid)
        {
            return goal;
        }

        goal.UpdateTags(tags);
        if (goal.IsValid)
        {
            goal.UpdateDeadline(deadline);
        }

        return goal;
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || name.Length > GoalNameLength)
        {
            SetError(new ErrorModel(ErrorType.ValidationError, "Invalid goal name"));
            return;
        }
        Name = name;
    }
    public void UpdateDescription(string? description)
    {
        description ??= string.Empty;
        if (description.Length > GoalDescriptionLength)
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
    public void UpdateDeadline(DateTime? deadline)
    {
        if (deadline is not null && DateTime.UtcNow >= deadline)
        {
            SetError(new ErrorModel(ErrorType.ValidationError, "Invalid deadline"));
            return;
        }
        Deadline = deadline;
    }

    public void AddPlan(Plan plan)
    {
        if (plan is null)
        {
            SetError(new ErrorModel(ErrorType.ValidationError, "plan is null"));
            return;
        }
        if (_plans.Any(existing => existing.Id == plan.Id))
        {
            return;
        }

        if (plan.Error is { } error)
        {
            SetError(error);
            return;
        }
        if (plan.GoalId is not null && plan.GoalId != Id)
        {
            SetError(new ErrorModel(ErrorType.ValidationError, "Plan already belongs to another goal."));
            return;
        }

        plan.AttachToGoal(this);
        _plans.Add(plan);
    }

    public void RemovePlan(Plan plan)
    {
        if (plan is null)
        {
            SetError(new ErrorModel(ErrorType.ValidationError, "plan is null"));
            return;
        }
        Plan? existing = _plans.Find(candidate => candidate.Id == plan.Id);
        if (existing is not null)
        {
            existing.DetachFromGoal();
            _plans.Remove(existing);
        }
    }

    public void UpdateStatus(Status status)
    {
        Status = status;
    }
}
