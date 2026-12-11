using Recipes.Service.Data.Enums;

namespace Recipes.BL.Appeals.Entities;

public class AppealModel
{
    public Guid Id { get; set; }
    public Guid RecipeId { get; set; }
    public string RecipeName { get; set; } = null!;       // computed: из Recipe
    public Guid SenderId { get; set; }
    public string SenderName { get; set; } = null!;       // computed: из Sender
    public Guid? EmployeeId { get; set; }
    public string? EmployeeName { get; set; }             // computed: из Employee
    public DateTime CreationDate { get; set; }
    public DateTime? ClosingDate { get; set; }
    public StatusAppeal StatusAppeal { get; set; }
    public string Message { get; set; } = null!;
}