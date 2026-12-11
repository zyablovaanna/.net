using Recipes.Service.Data.Enums;

namespace Recipes.BL.Recipes.Entities;

public class CreateCompositionModel
{
    public string IngredientName { get; set; } = null!;
    public string? IngredientType { get; set; }
    public decimal Quantity { get; set; }
    public MeasureUnit MeasureUnit { get; set; }
}