using Recipes.Service.Data.Enums;

namespace Recipes.BL.Users;

public interface IUsersManager
{
    void AssignRole(Guid adminId, Guid userId, Role role);
    void DeleteUser(Guid adminId, Guid userId);
}