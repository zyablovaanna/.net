using Recipes.BL.Ratings.Entities;

namespace Recipes.BL.Ratings;

public interface IRatingsManager
{
    RecipeRatingModel RateRecipe(Guid userId, Guid recipeId, int rating);
}