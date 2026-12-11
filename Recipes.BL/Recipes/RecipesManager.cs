using AutoMapper;
using Context.Context;
using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Recipes.BL.Recipes.Entities;
using Recipes.Service.Data.Enums;

namespace Recipes.BL.Recipes;

public class RecipesManager : IRecipesManager
{
    private readonly IDbContextFactory<RecipesContext> _dbContextFactory;
    private readonly IMapper _mapper;

    public RecipesManager(IDbContextFactory<RecipesContext> dbContextFactory, IMapper mapper)
    {
        _dbContextFactory = dbContextFactory;
        _mapper = mapper;
    }

    public RecipeModel CreateRecipe(CreateRecipeModel model)
    {
        Validate(model.Name, model.Steps.Count);
        using var db = _dbContextFactory.CreateDbContext();

        var author = db.Users.FirstOrDefault(u => u.Id == model.AuthorId);
        if (author is null) throw new ArgumentException("Author not found.");
        if (db.Recipes.Any(x => x.Name == model.Name && x.Author.Id == model.AuthorId))
            throw new ArgumentException("You already have a recipe with this name.");

        var entity = _mapper.Map<RecipeEntity>(model);
        entity.Author = author;
        entity.CreationDate = DateTime.Now;
        FillStepsAndCompositions(db, entity, model.Steps, model.Compositions);

        db.Recipes.Add(entity);
        db.SaveChanges();
        return _mapper.Map<RecipeModel>(entity);
    }

    public RecipeModel PublishRecipe(Guid recipeId, Guid authorId)
    {
        using var db = _dbContextFactory.CreateDbContext();
        var recipe = GetOwnRecipe(db, recipeId, authorId);
        if (recipe.PublicationDate != null) throw new ArgumentException("Recipe is already published.");
        if (!recipe.Steps.Any()) throw new ArgumentException("Cannot publish a recipe without steps.");

        recipe.PublicationDate = DateTime.Now;
        db.SaveChanges();
        return _mapper.Map<RecipeModel>(recipe);
    }

    public RecipeModel UpdateRecipe(Guid recipeId, Guid authorId, UpdateRecipeModel model)
    {
        Validate(model.Name, model.Steps.Count);
        using var db = _dbContextFactory.CreateDbContext();
        var recipe = GetOwnRecipe(db, recipeId, authorId);

        recipe.Name = model.Name;
        recipe.Complexity = model.Complexity;
        recipe.Spiciness = model.Spiciness;
        recipe.CookingTime = model.CookingTime;
        recipe.Occasion = model.Occasion;
        recipe.TypeDish = model.TypeDish;
        recipe.Cuisine = model.Cuisine;
        recipe.Meal = model.Meal;
        recipe.LinkPhoto = model.LinkPhoto;

        db.Steps.RemoveRange(recipe.Steps);
        db.Compositions.RemoveRange(recipe.Compositions);
        FillStepsAndCompositions(db, recipe, model.Steps, model.Compositions);

        db.SaveChanges();
        return _mapper.Map<RecipeModel>(recipe);
    }

    public void DeleteRecipe(Guid recipeId, Guid requesterId)
    {
        using var db = _dbContextFactory.CreateDbContext();
        var recipe = db.Recipes.Include(x => x.Author).FirstOrDefault(x => x.Id == recipeId);
        if (recipe is null) throw new ArgumentException("Recipe not found.");

        var requester = db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefault(u => u.Id == requesterId);
        var isAdmin = requester != null && requester.UserRoles.Any(ur => ur.Role.Name == Role.Admin);
        if (recipe.Author.Id != requesterId && !isAdmin)
            throw new ArgumentException("Only the author or admin can delete the recipe.");

        db.Recipes.Remove(recipe);
        db.SaveChanges();
    }

    private RecipeEntity GetOwnRecipe(RecipesContext db, Guid recipeId, Guid authorId)
    {
        var recipe = db.Recipes.Include(x => x.Author).Include(x => x.Steps).Include(x => x.Compositions)
            .FirstOrDefault(x => x.Id == recipeId);
        if (recipe is null) throw new ArgumentException("Recipe not found.");
        if (recipe.Author.Id != authorId) throw new ArgumentException("Only the author can modify this recipe.");
        return recipe;
    }

    private static void Validate(string name, int stepsCount)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Recipe name must not be empty.");
        if (stepsCount == 0) throw new ArgumentException("Recipe must have at least one step.");
    }

    private void FillStepsAndCompositions(RecipesContext db, RecipeEntity recipe,
        List<CreateStepModel> steps, List<CreateCompositionModel> compositions)
    {
        recipe.Steps = _mapper.Map<List<StepEntity>>(steps);
        foreach (var step in recipe.Steps)
        {
            step.CreationTime = DateTime.Now;
            step.ModificationTime = DateTime.Now;
        }
        var stepsList = _mapper.Map<List<StepEntity>>(steps);
        for (var i = 0; i < stepsList.Count - 1; i++)
            stepsList[i].StepNext = stepsList[i + 1];
        recipe.Steps = stepsList;

        recipe.Compositions = new List<CompositionEntity>();
        foreach (var c in compositions)
        {
            var ingredient = db.Ingredients.FirstOrDefault(i => i.Name.ToLower() == c.IngredientName.ToLower());
            if (ingredient is null)
            {
                ingredient = new IngredientEntity { Name = c.IngredientName, Type = c.IngredientType ?? "other" };
                db.Ingredients.Add(ingredient);
            }
            recipe.Compositions.Add(new CompositionEntity
            {
                Ingredient = ingredient,
                Quantity = c.Quantity,
                MeasureUnit = c.MeasureUnit
            });
        }
    }
}