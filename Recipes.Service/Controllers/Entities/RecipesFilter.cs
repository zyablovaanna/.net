using Data.Enums;

namespace Recipes.Service.Controllers.Entities;

/// <summary>Query-параметры:</summary>
public class RecipesFilter
{
    public string? Name { get; set; }
    public Meal? Meal { get; set; }
    public string? Cuisine { get; set; }
    public string? TypeDish { get; set; }
    public string? Occasion { get; set; }
    public int? MaxCookingTime { get; set; }
}