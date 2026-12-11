using Recipes.BL.Recipes.Entities;

namespace Recipes.BL.Recipes;

public interface IRecipesManager
{
    RecipeModel CreateRecipe(CreateRecipeModel model);
    RecipeModel PublishRecipe(Guid recipeId, Guid authorId);
    RecipeModel UpdateRecipe(Guid recipeId, Guid authorId, UpdateRecipeModel model);
    void DeleteRecipe(Guid recipeId, Guid requesterId);
}