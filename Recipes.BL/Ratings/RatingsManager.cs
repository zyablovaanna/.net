using AutoMapper;
using Context.Context;
using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Recipes.BL.Ratings.Entities;

namespace Recipes.BL.Ratings;

public class RatingsManager : IRatingsManager
{
    private readonly IDbContextFactory<RecipesContext> _dbContextFactory;
    private readonly IMapper _mapper;

    public RatingsManager(IDbContextFactory<RecipesContext> dbContextFactory, IMapper mapper)
    {
        _dbContextFactory = dbContextFactory;
        _mapper = mapper;
    }

    public RecipeRatingModel RateRecipe(Guid userId, Guid recipeId, int rating)
    {
        if (rating < 1 || rating > 5) throw new ArgumentException("Rating must be between 1 and 5.");
        using var db = _dbContextFactory.CreateDbContext();

        var recipe = db.Recipes.Include(x => x.Author).FirstOrDefault(x => x.Id == recipeId);
        if (recipe is null) throw new ArgumentException("Recipe not found.");
        if (recipe.PublicationDate == null) throw new ArgumentException("Cannot rate an unpublished recipe.");
        if (recipe.Author.Id == userId) throw new ArgumentException("You cannot rate your own recipe.");

        var user = db.Users.FirstOrDefault(x => x.Id == userId);
        if (user is null) throw new ArgumentException("User not found.");

        var existing = db.Ratings.FirstOrDefault(x => x.User.Id == userId && x.Recipe.Id == recipeId);
        if (existing != null)
        {
            existing.Rating = rating;
            existing.DateRating = DateTime.Now;
        }
        else
        {
            existing = new RecipeRatingEntity
            {
                User = user,
                Recipe = recipe,
                Rating = rating,
                DateRating = DateTime.Now
            };
            db.Ratings.Add(existing);
        }
        db.SaveChanges();

        return _mapper.Map<RecipeRatingModel>(db.Ratings.Include(x => x.User).First(x => x.Id == existing.Id));
    }
}