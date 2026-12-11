using AutoMapper;
using Context.Context;
using Microsoft.EntityFrameworkCore;
using Recipes.BL.Users.Entities;

namespace Recipes.BL.Users;

public class UsersProvider : IUsersProvider
{
    private readonly IDbContextFactory<RecipesContext> _dbContextFactory;
    private readonly IMapper _mapper;

    public UsersProvider(IDbContextFactory<RecipesContext> dbContextFactory, IMapper mapper)
    {
        _dbContextFactory = dbContextFactory;
        _mapper = mapper;
    }

    public IEnumerable<UserModel> GetUsers()
    {
        using var db = _dbContextFactory.CreateDbContext();
        var users = db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ToList();
        return _mapper.Map<List<UserModel>>(users);
    }

    public UserModel GetUserInfo(Guid userId)
    {
        using var db = _dbContextFactory.CreateDbContext();
        var user = db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefault(u => u.Id == userId);
        if (user is null) throw new ArgumentException("User not found.");
        return _mapper.Map<UserModel>(user);
    }
}