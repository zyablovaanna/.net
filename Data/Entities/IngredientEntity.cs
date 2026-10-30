namespace Data.Entities;



public class IngredientEntity : BaseEntity
{
    public string Name { get; set; } = null!;
    public string Type { get; set; } = null!;

    public ICollection<CompositionEntity> Compositions { get; set; }
}