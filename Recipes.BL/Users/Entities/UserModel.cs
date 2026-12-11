namespace Recipes.BL.Users.Entities;

public class UserModel
{
    public Guid Id { get; set; }
    public string Name { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public string Login { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateOnly DateRegistration { get; set; }
    public int Age { get; set; }                          // computed: AgeHelper
    public List<string> Roles { get; set; } = new();      // computed: из UserRoles
}