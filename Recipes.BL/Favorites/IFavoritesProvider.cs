using Recipes.BL.Recipes.Entities;

namespace Recipes.BL.Favorites;

public interface IFavoritesProvider
{
    IEnumerable<RecipeModel> GetFavorites(Guid userId);
}