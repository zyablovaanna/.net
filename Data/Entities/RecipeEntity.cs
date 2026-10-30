using Data.Enums;

namespace Data.Entities;

public class RecipeEntity : BaseEntity
{
    public UserEntity Author { get; set; }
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

    public ICollection<StepEntity> Steps { get; set; } =  new List<StepEntity>();
    public ICollection<CompositionEntity> Compositions { get; set; } =  new List<CompositionEntity>();
    public ICollection<RecipeRatingEntity> Ratings { get; set; } =  new List<RecipeRatingEntity>();
    public ICollection<FavoriteEntity> Favorites { get; set; } =  new List<FavoriteEntity>();



}