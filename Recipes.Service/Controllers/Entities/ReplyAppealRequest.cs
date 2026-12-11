namespace Recipes.Service.Controllers.Entities;

using System.ComponentModel.DataAnnotations;

public class ReplyAppealRequest
{
    public Guid EmployeeId { get; set; } 
    [Required]
    public string Reply { get; set; } = null!;
}