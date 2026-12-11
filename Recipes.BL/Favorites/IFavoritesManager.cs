namespace Recipes.BL.Favorites;

public interface IFavoritesManager
{
    void AddToFavorites(Guid userId, Guid recipeId);
    void RemoveFromFavorites(Guid userId, Guid recipeId);
}