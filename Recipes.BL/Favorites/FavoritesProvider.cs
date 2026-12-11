using AutoMapper;
using Context.Context;
using Microsoft.EntityFrameworkCore;
using Recipes.BL.Recipes.Entities;

namespace Recipes.BL.Favorites;

public class FavoritesProvider : IFavoritesProvider
{
    private readonly IDbContextFactory<RecipesContext> _dbContextFactory;
    private readonly IMapper _mapper;

    public FavoritesProvider(IDbContextFactory<RecipesContext> dbContextFactory, IMapper mapper)
    {
        _dbContextFactory = dbContextFactory;
        _mapper = mapper;
    }

    public IEnumerable<RecipeModel> GetFavorites(Guid userId)
    {
        using var db = _dbContextFactory.CreateDbContext();
        var recipes = db.Favorites.Where(f => f.User.Id == userId)
            .Select(f => f.Recipe)
            .Include(r => r.Author).Include(r => r.Ratings).Include(r => r.Favorites)
            .ToList();
        return _mapper.Map<List<RecipeModel>>(recipes);
    }
}