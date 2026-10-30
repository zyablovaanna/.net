
namespace Data.Entities;


public class StepEntity : BaseEntity
{
    public DateTime ModificationTime { get; set; }
    public DateTime CreationTime { get; set; } 
    
    public virtual RecipeEntity Recipe { get; set; } = null!; 
    public virtual StepEntity? StepNext { get; set; }

    public string TextStep { get; set; } = null!;
    public string? LinkPhoto { get; set; }
}