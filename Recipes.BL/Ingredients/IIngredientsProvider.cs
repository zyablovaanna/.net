using Data.Entities;
using  Recipes.BL.Ingredients.Entities;

namespace Recipes.BL.Ingredients;
public interface IIngredientsProvider
{
    IEnumerable<IngredientModel> GetIngredients();
}