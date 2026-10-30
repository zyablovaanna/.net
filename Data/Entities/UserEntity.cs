

namespace Data.Entities;

public class UserEntity: BaseEntity
{
    public DateTime ModificationTime { get; set; } 
    public DateTime CreationTime { get; set; }
    
    public string Name { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public string Login { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateOnly DateRegistration { get; set; }
    public DateTime BirthDay { get; set; }
    public string? LinkPhoto { get; set; }


    public ICollection<UserRoleEntity> UserRoles { get; set; } = new List<UserRoleEntity>();
    public ICollection<RecipeEntity> Recipes { get; set; } =  new List<RecipeEntity>();
    public ICollection<RecipeRatingEntity> Ratings { get; set; } = new List<RecipeRatingEntity>();
    public ICollection<FavoriteEntity> Favorites { get; set; } =  new List<FavoriteEntity>();
}