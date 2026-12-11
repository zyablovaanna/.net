namespace Recipes.Service.Controllers.Entities;

using Recipes.BL.Recipes.Entities;


/// <summary>Обёртка списка</summary>
public class RecipesListResponse
{
    public List<RecipeModel> Recipes { get; set; } = new();
}