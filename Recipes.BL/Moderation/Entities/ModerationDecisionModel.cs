using Recipes.Service.Data.Enums;

namespace Recipes.BL.Moderation.Entities;

public class ModerationDecisionModel
{
    public Guid Id { get; set; }
    public Guid RecipeId { get; set; }
    public string ModeratorName { get; set; } = null!;    // computed: из Moderator
    public string? Comment { get; set; }
    public DateTime DecisionDate { get; set; }
    public StatusDecision StatusDecision { get; set; }
}