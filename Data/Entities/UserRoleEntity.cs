namespace Data.Entities;
public class UserRoleEntity : BaseEntity
{

    public RoleEntity Role { get; set; } = null!;
    
    public UserEntity User { get; set; } = null!;
}


