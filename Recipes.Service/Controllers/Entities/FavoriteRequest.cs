namespace Recipes.Service.Controllers.Entities;

public class FavoriteRequest
{
    public Guid UserId { get; set; }  
    public Guid RecipeId { get; set; }
}