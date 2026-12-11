using AutoMapper;
using Context.Context;
using Microsoft.EntityFrameworkCore;
using Recipes.BL.Ratings.Entities;

namespace Recipes.BL.Ratings;

public class RatingsProvider : IRatingsProvider
{
    private readonly IDbContextFactory<RecipesContext> _dbContextFactory;
    private readonly IMapper _mapper;

    public RatingsProvider(IDbContextFactory<RecipesContext> dbContextFactory, IMapper mapper)
    {
        _dbContextFactory = dbContextFactory;
        _mapper = mapper;
    }

    public IEnumerable<RecipeRatingModel> GetRecipeRatings(Guid recipeId)
    {
        using var db = _dbContextFactory.CreateDbContext();
        var ratings = db.Ratings.Include(x => x.User).Where(x => x.Recipe.Id == recipeId).ToList();
        return _mapper.Map<List<RecipeRatingModel>>(ratings);
    }
}