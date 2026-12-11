using Data.Enums;
using Recipes.Service.Data.Enums;

namespace Recipes.BL.Recipes.Entities;

/// <summary>Фильтр ленты: все поля nullable — нет значения = нет фильтра</summary>
public class RecipesModelFilter
{
    public string? Name { get; set; }
    public Meal? Meal { get; set; }
    public string? Cuisine { get; set; }
    public string? TypeDish { get; set; }
    public string? Occasion { get; set; }
    public int? MaxCookingTime { get; set; }
}