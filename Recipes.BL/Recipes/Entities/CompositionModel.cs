using Recipes.Service.Data.Enums;

namespace Recipes.BL.Recipes.Entities;

public class CompositionModel
{
    public string IngredientName { get; set; } = null!;   // computed: из Ingredient
    public string IngredientType { get; set; } = null!;   // computed: из Ingredient
    public decimal Quantity { get; set; }
    public MeasureUnit MeasureUnit { get; set; }
}