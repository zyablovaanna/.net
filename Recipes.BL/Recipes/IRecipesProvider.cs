using Recipes.BL.Recipes.Entities;

namespace Recipes.BL.Recipes;

public interface IRecipesProvider
{
    IEnumerable<RecipeModel> GetRecipes(RecipesModelFilter? filter = null);
    RecipeModel GetRecipeInfo(Guid recipeId);
    RecipeModel GetRandomRecipe();
    IEnumerable<RecipeModel> GetAuthorRecipes(Guid authorId);
}