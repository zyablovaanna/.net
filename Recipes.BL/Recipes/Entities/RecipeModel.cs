using Data.Enums;
using Recipes.BL.Moderation.Entities;
using Recipes.Service.Data.Enums;

namespace Recipes.BL.Recipes.Entities;

/// <summary>Полная карточка рецепта для выдачи клиенту</summary>
public class RecipeModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public int Complexity { get; set; }
    public int Spiciness { get; set; }
    public int CookingTime { get; set; }
    public DateTime CreationDate { get; set; }
    public DateTime? PublicationDate { get; set; }
    public string? Occasion { get; set; }
    public string? TypeDish { get; set; }
    public string? Cuisine { get; set; }
    public Meal? Meal { get; set; }
    public string? LinkPhoto { get; set; }
    public string AuthorName { get; set; } = null!;      // computed: из Author
    public double AverageRating { get; set; }             // computed: из Ratings
    public int FavoritesCount { get; set; }               // computed: из Favorites
    public List<StepModel> Steps { get; set; } = new();
    public List<CompositionModel> Compositions { get; set; } = new();
    public List<ModerationDecisionModel> ModerationDecisions { get; set; } = new();
}