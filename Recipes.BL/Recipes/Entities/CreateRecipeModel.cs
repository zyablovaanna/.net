using Data.Enums;
using Recipes.Service.Data.Enums;

namespace Recipes.BL.Recipes.Entities;

/// <summary>Данные для создания рецепта. Системные поля (Id, даты) ставит менеджер</summary>
public class CreateRecipeModel
{
    public Guid AuthorId { get; set; }
    public string Name { get; set; } = null!;
    public int Complexity { get; set; }
    public int Spiciness { get; set; }
    public int CookingTime { get; set; }
    public string? Occasion { get; set; }
    public string? TypeDish { get; set; }
    public string? Cuisine { get; set; }
    public Meal? Meal { get; set; }
    public string? LinkPhoto { get; set; }
    public List<CreateStepModel> Steps { get; set; } = new();
    public List<CreateCompositionModel> Compositions { get; set; } = new();
}