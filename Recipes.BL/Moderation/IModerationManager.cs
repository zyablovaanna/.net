using Recipes.BL.Moderation.Entities;
using Recipes.Service.Data.Enums;

namespace Recipes.BL.Moderation;

public interface IModerationManager
{
    ModerationDecisionModel CreateDecision(Guid moderatorId, Guid recipeId, StatusDecision status, string? comment);
}