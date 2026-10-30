namespace Data.Entities;

public class RecipeRatingEntity : BaseEntity
{
    public UserEntity User { get; set; } = null!;
    public RecipeEntity Recipe { get; set; } = null!;
    public int Rating { get; set; }
    public DateTime DateRating { get; set; }
}