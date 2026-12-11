namespace Recipes.BL.Appeals.Entities;

public class CreateAppealModel
{
    public Guid SenderId { get; set; }
    public Guid RecipeId { get; set; }
    public string Message { get; set; } = null!;
}