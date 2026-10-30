
using Recipes.Service.Data.Enums;
namespace Data.Entities;

public class ModerationDecisionEntity : BaseEntity
{
    public RecipeEntity Recipe { get; set; } = null!;
    
    public UserEntity Moderator { get; set; } = null!;
    
    public string? Comment { get; set; }
    
    public DateTime DecisionDate { get; set; }
    public StatusDecision StatusDecision { get; set; }  
}