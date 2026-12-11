using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Context.Context;
using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using Recipes.BL.Auth.Entities;
using Recipes.Service.Data.Enums;

namespace Recipes.BL.Auth;

public class AuthProvider : IAuthProvider
{
    private readonly IDbContextFactory<RecipesContext>  _dbContextFactory;
    private readonly IConfiguration _configuration;

    public AuthProvider(IDbContextFactory<RecipesContext> dbContextFactory, IConfiguration configuration)
    {
        _dbContextFactory = dbContextFactory;
        _configuration = configuration;
    }

    public async Task<Guid> RegisterAsync(RegisterModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Login)) throw new ArgumentException("Login is required.");
        if (string.IsNullOrWhiteSpace(model.Email)) throw new ArgumentException("Email is required.");

        var db = _dbContextFactory.CreateDbContext();
        if (await db.Users.AnyAsync(x => x.Login == model.Login )) 
            throw new ArgumentException("Login already taken.");
        if (await db.Users.AnyAsync(x => x.Email == model.Email ))
            throw new ArgumentException("Email already registered.");
        var user = new UserEntity()
        {
            Surname = model.Surname,
            Email = model.Email,
            Name = model.Name,
            Login = model.Login,
            BirthDay = model.BirthDay,
            DateRegistration = DateOnly.FromDateTime(DateTime.Now),
        };
        db.Users.Add(user);
        var defaultRole = await db.Roles.FirstOrDefaultAsync(r => r.Name == Role.User);
        if (defaultRole != null) db.UserRoles.Add(new UserRoleEntity { User = user, Role = defaultRole });
        
        await  db.SaveChangesAsync();
        return user.Id;
    }

    public async Task<TokensResponse> LoginAsync(LoginModel model)
    {

        var db = _dbContextFactory.CreateDbContext();
        var user = await db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefaultAsync(u => u.Login == model.Login);
        if (user is null) throw new ArgumentException("User not found.");
        var roles = user.UserRoles.Select(ur => ur.Role.Name.ToString()).ToList();
        return new TokensResponse
        {
            AccessToken = GenerateJwt(user, roles),
            UserId = user.Id,
            Login = user.Login,
            Roles = roles
        };
    }
    private string GenerateJwt(UserEntity user, List<string> roles)
    {
        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_configuration["Jwt:SecretKey"]!));
        var claims = new List<Claim>
        {
            new("userId", user.Id.ToString()),
            new(ClaimTypes.Name, user.Login)
        };
        claims.AddRange(roles.Select(r => new Claim(ClaimTypes.Role, r)));

        var jwt = new JwtSecurityToken(
            issuer: _configuration["Jwt:Issuer"],
            audience: _configuration["Jwt:Audience"],
            claims: claims,
            expires: DateTime.UtcNow.AddHours(8),
            signingCredentials: new SigningCredentials(key, SecurityAlgorithms.HmacSha256));
        return new JwtSecurityTokenHandler().WriteToken(jwt);
    }
}