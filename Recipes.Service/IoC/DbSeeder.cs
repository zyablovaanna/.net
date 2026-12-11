using Context.Context;
using Data.Entities;
using Recipes.Service.Data.Enums;

namespace Recipes.Service.IoC;

public static class DbSeeder
{
    public static void Seed(RecipesContext db)
    {
        if (!db.Roles.Any())
        {
            db.Roles.AddRange(Enum.GetValues<Role>().Select(r => new RoleEntity { Name = r }));
            db.SaveChanges();
        }

        if (!db.Users.Any())
        {
            var users = new (string Login, Role Role)[]
            {
                ("admin", Role.Admin),
                ("author", Role.User),
                ("moderator", Role.Moderator),
                ("support", Role.Support)
            };

            foreach (var (login, role) in users)
            {
                var user = new UserEntity
                {
                    Name = char.ToUpper(login[0]) + login[1..],
                    Surname = "Testov",
                    Login = login,
                    Email = $"{login}@recipes.local",
                    BirthDay = new DateTime(2000, 1, 1),
                    DateRegistration = DateOnly.FromDateTime(DateTime.Now)
                };
                db.Users.Add(user);
                db.SaveChanges();
                db.UserRoles.Add(new UserRoleEntity
                {
                    User = user,
                    Role = db.Roles.First(r => r.Name == role)
                });
            }
            db.SaveChanges();
        }
    }
}