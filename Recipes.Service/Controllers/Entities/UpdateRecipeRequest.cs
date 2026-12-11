using Data.Enums;

namespace Recipes.Service.Controllers.Entities;
using Data.Enums;
using System.ComponentModel.DataAnnotations;


public class UpdateRecipeRequest
{
    public Guid AuthorId { get; set; }

    [Required, MaxLength(200)]
    public string Name { get; set; } = null!;

    [Range(1, 5)] public int Complexity { get; set; }
    [Range(0, 5)] public int Spiciness { get; set; }
    [Range(1, 1440)] public int CookingTime { get; set; }

    public string? Occasion { get; set; }
    public string? TypeDish { get; set; }
    public string? Cuisine { get; set; }
    public Meal? Meal { get; set; }
    public string? LinkPhoto { get; set; }

    [MinLength(1, ErrorMessage = "Recipe must have at least one step")]
    public List<CreateStepRequest> Steps { get; set; } = new();
    public List<CreateCompositionRequest> Compositions { get; set; } = new();
}