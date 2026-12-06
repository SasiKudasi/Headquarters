using Core.Shared.Entities;
using Core.Shared.ResultModels;
using Planing.Core.Enums;

namespace Planing.Core.Plans;

public class PlanItem : Entity<Guid>
{
    public string Name { get; private set; } = string.Empty;
    public Status Status { get; private set; } = Status.Created;
    public Guid PlanId { get; private set; }
    public Plan Plan { get; private set; } = null!;

    private PlanItem()
    {
    }

    internal static PlanItem Create(string name, Plan plan)
    {
        var item = new PlanItem
        {
            Id = Guid.NewGuid(),
            PlanId = plan.Id,
            Plan = plan
        };
        item.UpdateName(name);
        return item;
    }

    public void UpdateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            SetError(new ErrorModel(ErrorType.ValidationError, "Invalid plan item name"));
            return;
        }
        Name = name;
    }

    public void UpdateStatus(Status status)
    {
        Status = status;
    }
}
