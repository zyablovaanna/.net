namespace Recipes.BL.Auth.Entities;

public class TokensResponse
{
    public string AccessToken { get; set; } = null!;
    public Guid UserId { get; set; }
    public string Login { get; set; } = null!;
    public List<string> Roles { get; set; } = new();
}