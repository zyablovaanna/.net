using Context.Context;
using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Recipes.Service.Data.Enums;

namespace Recipes.BL.Users;

public class UsersManager : IUsersManager
{
    private readonly IDbContextFactory<RecipesContext> _dbContextFactory;

    public UsersManager(IDbContextFactory<RecipesContext> dbContextFactory)
    {
        _dbContextFactory = dbContextFactory;
    }

    public void AssignRole(Guid adminId, Guid userId, Role role)
    {
        using var db = _dbContextFactory.CreateDbContext();
        CheckAdmin(db, adminId);

        var user = db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefault(u => u.Id == userId);
        if (user is null) throw new ArgumentException("User not found.");
        if (user.UserRoles.Any(ur => ur.Role.Name == role))
            throw new ArgumentException("User already has this role.");

        var roleEntity = db.Roles.First(r => r.Name == role);
        db.UserRoles.Add(new UserRoleEntity { User = user, Role = roleEntity });
        db.SaveChanges();
    }

    public void DeleteUser(Guid adminId, Guid userId)
    {
        using var db = _dbContextFactory.CreateDbContext();
        CheckAdmin(db, adminId);
        if (adminId == userId) throw new ArgumentException("Admin cannot delete himself.");

        db.Recipes.Where(r => r.Author.Id == userId).ExecuteDelete();
        db.Appeals.Where(a => a.Sender.Id == userId || a.Employee!.Id == userId).ExecuteDelete();
        db.ModerationDecisions.Where(d => d.Moderator.Id == userId).ExecuteDelete();
        db.Users.Where(u => u.Id == userId).ExecuteDelete();
    }

    private static void CheckAdmin(RecipesContext db, Guid adminId)
    {
        var admin = db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefault(u => u.Id == adminId);
        if (admin is null || !admin.UserRoles.Any(ur => ur.Role.Name == Role.Admin))
            throw new ArgumentException("Only admin can perform this action.");
    }
}