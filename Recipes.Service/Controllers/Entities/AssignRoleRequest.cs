namespace Recipes.Service.Controllers.Entities;
using Recipes.Service.Data.Enums;

public class AssignRoleRequest
{
    public Guid AdminId { get; set; } // TODO этап 2: из токена
    public Role Role { get; set; }
}