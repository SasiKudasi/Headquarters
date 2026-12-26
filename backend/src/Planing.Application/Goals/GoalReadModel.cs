using Contracts.Responses;
using Planing.Core.Enums;

namespace Planing.Application.Goals;

public sealed record GoalReadModel(
    Guid Id,
    string Name,
    string Description,
    DateTime CreatedAt,
    DateTime? Deadline,
    Status Status,
    IReadOnlyList<TagResponse> Tags,
    IReadOnlyList<GoalPlanSummary> Plans);

public sealed record GoalPlanSummary(Guid Id, string Name, Status Status);
