using Recipes.BL.Users.Entities;

namespace Recipes.BL.Users;

public interface IUsersProvider
{
    IEnumerable<UserModel> GetUsers();
    UserModel GetUserInfo(Guid userId);
}