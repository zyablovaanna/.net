namespace Recipes.BL.Auth.Entities;

public class RegisterModel
{
    public string Name { get; set; } = null!;
    public string Surname { get; set; } = null!;
    public string Login { get; set; } = null!;
    public string Email { get; set; } = null!;
    public DateTime BirthDay { get; set; }
}