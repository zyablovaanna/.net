using Recipes.BL.Ratings.Entities;

namespace Recipes.BL.Ratings;

public interface IRatingsProvider
{
    IEnumerable<RecipeRatingModel> GetRecipeRatings(Guid recipeId);
}