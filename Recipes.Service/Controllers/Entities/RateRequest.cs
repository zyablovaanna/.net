namespace Recipes.Service.Controllers.Entities;
using System.ComponentModel.DataAnnotations;

public class RateRequest
{
    public Guid UserId { get; set; }   
    public Guid RecipeId { get; set; }
    [Range(1, 5)] public int Rating { get; set; }
}