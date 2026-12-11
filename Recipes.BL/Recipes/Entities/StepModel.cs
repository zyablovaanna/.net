namespace Recipes.BL.Recipes.Entities;

public class StepModel
{
    public Guid Id { get; set; }
    public string TextStep { get; set; } = null!;
    public string? LinkPhoto { get; set; }
}