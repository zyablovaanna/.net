
namespace Data.Entities;


public class FavoriteEntity : BaseEntity
{
    public UserEntity User { get; set; } = null!;
    public RecipeEntity Recipe { get; set; } = null!;
    
    public DateTime? DateAddition { get; set; }
}