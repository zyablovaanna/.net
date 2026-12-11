namespace Recipes.Service.Controllers.Entities;

using Recipes.Service.Data.Enums;

public class DecisionRequest
{
    public Guid ModeratorId { get; set; } // TODO этап 2: из токена
    public Guid RecipeId { get; set; }
    public StatusDecision Status { get; set; }
    public string? Comment { get; set; }
}