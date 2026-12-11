using Recipes.BL.Recipes.Entities;

namespace Recipes.BL.Moderation;

public interface IModerationProvider
{
    IEnumerable<RecipeModel> GetRecipesForModeration();
}