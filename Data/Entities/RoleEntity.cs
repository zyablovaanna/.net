namespace Data.Entities;
using Recipes.Service.Data.Enums;

public class RoleEntity : BaseEntity
{
    public Role Name { get; set; } 
    public string? Description { get; set; }

    public ICollection<UserRoleEntity> UserRoles { get; set; } = new List<UserRoleEntity>();
}