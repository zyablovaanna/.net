using AutoMapper;
using Context.Context;
using Microsoft.EntityFrameworkCore;
using Recipes.BL.Recipes.Entities;

namespace Recipes.BL.Moderation;

public class ModerationProvider : IModerationProvider
{
    private readonly IDbContextFactory<RecipesContext> _dbContextFactory;
    private readonly IMapper _mapper;

    public ModerationProvider(IDbContextFactory<RecipesContext> dbContextFactory, IMapper mapper)
    {
        _dbContextFactory = dbContextFactory;
        _mapper = mapper;
    }

    public IEnumerable<RecipeModel> GetRecipesForModeration()
    {
        using var db = _dbContextFactory.CreateDbContext();
        var recipes = db.Recipes
            .Where(r => r.PublicationDate != null && !db.ModerationDecisions.Any(d => d.Recipe.Id == r.Id))
            .Include(r => r.Author).Include(r => r.Ratings).Include(r => r.Favorites)
            .ToList();
        return _mapper.Map<List<RecipeModel>>(recipes);
    }
}