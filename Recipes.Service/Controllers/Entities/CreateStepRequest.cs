using System.ComponentModel.DataAnnotations;

namespace Recipes.Service.Controllers.Entities;

public class CreateStepRequest
{
    [Required]
    public string TextStep { get; set; } = null!;
    public string? LinkPhoto { get; set; }
}