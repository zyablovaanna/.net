
using Recipes.Service.Data.Enums;

namespace Data.Entities;

public class CompositionEntity : BaseEntity
{
    public RecipeEntity Recipe { get; set; } = null!;
    public IngredientEntity Ingredient { get; set; } = null!;

    public decimal Quantity { get; set; }
    public MeasureUnit MeasureUnit { get; set; } 
}