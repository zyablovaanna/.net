namespace Recipes.Service.Controllers.Entities;

using System.ComponentModel.DataAnnotations;
using Recipes.Service.Data.Enums;

public class CreateCompositionRequest
{
    [Required]
    public string IngredientName { get; set; } = null!;
    public string? IngredientType { get; set; }
    [Range(0.001, 99999)] public decimal Quantity { get; set; }
    public MeasureUnit MeasureUnit { get; set; }
}