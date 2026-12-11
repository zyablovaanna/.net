
using Recipes.BL.Auth.Entities;

namespace Recipes.BL.Auth;

public interface IAuthProvider
{
    Task<Guid> RegisterAsync(RegisterModel model);
    Task<TokensResponse> LoginAsync(LoginModel model);
}