namespace Recipes.Service.Controllers.Entities;

using System.ComponentModel.DataAnnotations;

public class CreateAppealRequest
{
    public Guid SenderId { get; set; } // TODO этап 2: из токена
    public Guid RecipeId { get; set; }
    [Required, MaxLength(2000)]
    public string Message { get; set; } = null!;
}