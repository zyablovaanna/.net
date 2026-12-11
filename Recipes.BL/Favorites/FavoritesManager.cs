using Context.Context;
using Data.Entities;
using Microsoft.EntityFrameworkCore;

namespace Recipes.BL.Favorites;

public class FavoritesManager : IFavoritesManager
{
    private readonly IDbContextFactory<RecipesContext> _dbContextFactory;

    public FavoritesManager(IDbContextFactory<RecipesContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public void AddToFavorites(Guid userId, Guid recipeId)
    {
        using var db = _dbContextFactory.CreateDbContext();
        if (db.Favorites.Any(f => f.User.Id == userId && f.Recipe.Id == recipeId))
            throw new ArgumentException("Recipe is already in favorites.");

        var user = db.Users.First(u => u.Id == userId);
        var recipe = db.Recipes.First(r => r.Id == recipeId);
        db.Favorites.Add(new FavoriteEntity { User = user, Recipe = recipe, DateAddition = DateTime.Now });
        db.SaveChanges();
    }

    public void RemoveFromFavorites(Guid userId, Guid recipeId)
    {
        using var db = _dbContextFactory.CreateDbContext();
        var favorite = db.Favorites.FirstOrDefault(f => f.User.Id == userId && f.Recipe.Id == recipeId);
        if (favorite is null) throw new ArgumentException("Recipe is not in favorites.");
        db.Favorites.Remove(favorite);
        db.SaveChanges();
    }
}