using Context.Context;
using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Recipes.BL.Ingredients.Entities;
namespace Recipes.BL.Ingredients;

public class IngredientsManager : IIngredientsManager
{
    private readonly IDbContextFactory<RecipesContext> _dbContextFactory;

    public IngredientsManager(DbContextFactory<RecipesContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public IngredientModel AddIngredient(string name, string type)
    {
        if (string.IsNullOrWhiteSpace(name)) throw new ArgumentException("Ingredient name must not be empty.");
        var db = _dbContextFactory.CreateDbContext();
        if (db.Ingredients.Any(i => i.Name.ToLower() == name.ToLower()))
            throw new Exception("Ingredient already exists.");

        var entity = new IngredientEntity() { Name = name, Type = type };
        db.Add(entity);
        db.SaveChanges();

        return new IngredientModel { Id = entity.Id, Name = entity.Name, Type = entity.Type };
    }

}
