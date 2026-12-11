namespace Recipes.Service.Controllers.Entities;
using System.ComponentModel.DataAnnotations;
public class AddIngredientRequest
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = null!;
    [Required]
    public string Type { get; set; } = null!;
}