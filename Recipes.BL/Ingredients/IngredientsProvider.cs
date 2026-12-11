using AutoMapper;
using Context.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Internal;
using Recipes.BL.Ingredients.Entities;
namespace Recipes.BL.Ingredients;

public class IngredientsProvider : IIngredientsProvider
{
    private readonly IDbContextFactory<RecipesContext> _dbContextFactory;
    private readonly IMapper _mapper;

    public IngredientsProvider(IDbContextFactory<RecipesContext> dbContextFactory, IMapper mapper)
    {
        _dbContextFactory = dbContextFactory;
        _mapper = mapper;
    }
    public IEnumerable<IngredientModel> GetIngredients()
    {
        using var db = _dbContextFactory.CreateDbContext();
        return _mapper.Map<IEnumerable<IngredientModel>>(db.Ingredients.ToList());
    }

}