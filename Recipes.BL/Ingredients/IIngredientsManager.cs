using Recipes.BL.Ingredients;
using Recipes.BL.Ingredients.Entities;

namespace Recipes.BL.Ingredients;

public interface IIngredientsManager
{
    IngredientModel AddIngredient(string name, string type);
}