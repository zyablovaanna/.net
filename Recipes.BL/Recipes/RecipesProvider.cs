using AutoMapper;
using Context.Context;
using Microsoft.EntityFrameworkCore;
using Recipes.BL.Moderation.Entities;
using Recipes.BL.Recipes.Entities;

namespace Recipes.BL.Recipes;

public class RecipesProvider : IRecipesProvider
{
    private readonly IDbContextFactory<RecipesContext> _dbContextFactory;
    private readonly IMapper _mapper;

    public RecipesProvider(IDbContextFactory<RecipesContext> dbContextFactory, IMapper mapper)
    {
        _dbContextFactory = dbContextFactory;
        _mapper = mapper;
    }

    public IEnumerable<RecipeModel> GetRecipes(RecipesModelFilter? filter = null)
    {
        using var db = _dbContextFactory.CreateDbContext();
        var query = db.Recipes.Where(x => x.PublicationDate != null).AsQueryable();

        if (filter != null)
        {
            if (!string.IsNullOrWhiteSpace(filter.Name))
                query = query.Where(x => EF.Functions.Like(x.Name, $"%{filter.Name}%"));
            if (filter.Meal != null) query = query.Where(x => x.Meal == filter.Meal);
            if (!string.IsNullOrWhiteSpace(filter.Cuisine)) query = query.Where(x => x.Cuisine == filter.Cuisine);
            if (!string.IsNullOrWhiteSpace(filter.TypeDish)) query = query.Where(x => x.TypeDish == filter.TypeDish);
            if (!string.IsNullOrWhiteSpace(filter.Occasion)) query = query.Where(x => x.Occasion == filter.Occasion);
            if (filter.MaxCookingTime != null) query = query.Where(x => x.CookingTime <= filter.MaxCookingTime);
        }

        var recipes = query.Include(x => x.Author).Include(x => x.Ratings).Include(x => x.Favorites).ToList();
        var models = _mapper.Map<List<RecipeModel>>(recipes);
        FillDecisions(db, models);
        return models;
    }

    public RecipeModel GetRecipeInfo(Guid recipeId)
    {
        using var db = _dbContextFactory.CreateDbContext();
        var recipe = db.Recipes
            .Include(x => x.Author)
            .Include(x => x.Ratings)
            .Include(x => x.Favorites)
            .Include(x => x.Steps)
            .Include(x => x.Compositions).ThenInclude(c => c.Ingredient)
            .FirstOrDefault(x => x.Id == recipeId);
        if (recipe is null) throw new ArgumentException("Recipe not found.");

        var model = _mapper.Map<RecipeModel>(recipe);
        FillDecisions(db, new List<RecipeModel> { model });
        return model;
    }

    public RecipeModel GetRandomRecipe()
    {
        using var db = _dbContextFactory.CreateDbContext();
        var ids = db.Recipes.Where(x => x.PublicationDate != null).Select(x => x.Id).ToList();
        if (ids.Count == 0) throw new ArgumentException("No published recipes.");
        return GetRecipeInfo(ids[Random.Shared.Next(ids.Count)]);
    }

    public IEnumerable<RecipeModel> GetAuthorRecipes(Guid authorId)
    {
        using var db = _dbContextFactory.CreateDbContext();
        var recipes = db.Recipes
            .Include(x => x.Author).Include(x => x.Ratings).Include(x => x.Favorites)
            .Where(x => x.Author.Id == authorId)
            .ToList();
        var models = _mapper.Map<List<RecipeModel>>(recipes);
        FillDecisions(db, models);
        return models;
    }

    private void FillDecisions(RecipesContext db, List<RecipeModel> models)
    {
        var ids = models.Select(m => m.Id).ToList();
        var decisions = db.ModerationDecisions.Include(d => d.Moderator)
            .Where(d => ids.Contains(d.Recipe.Id)).ToList();
        foreach (var model in models)
            model.ModerationDecisions = _mapper.Map<List<ModerationDecisionModel>>(
                decisions.Where(d => d.Recipe.Id == model.Id).ToList());
    }
}