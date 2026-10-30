using Recipes.Service.Data.Enums;
namespace Data.Entities;

public class AppealEntity : BaseEntity
{
    public RecipeEntity Recipe { get; set; } = null!;
    public UserEntity Sender { get; set; } = null!;
    public UserEntity? Employee { get; set; }
    
    public DateTime CreationDate { get; set; }
    public DateTime? ClosingDate { get; set; }
    public StatusAppeal StatusAppeal { get; set; } 
    public string Message { get; set; } = null!;
}