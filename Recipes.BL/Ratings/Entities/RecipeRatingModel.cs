namespace Recipes.BL.Ratings.Entities;

public class RecipeRatingModel
{
    public Guid Id { get; set; }
    public Guid UserId { get; set; }
    public string UserName { get; set; } = null!;         // computed: из User
    public Guid RecipeId { get; set; }
    public int Rating { get; set; }
    public DateTime DateRating { get; set; }
}