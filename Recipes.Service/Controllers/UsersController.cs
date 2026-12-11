using Microsoft.AspNetCore.Mvc;
using Recipes.BL.Users;
using Recipes.Service.Controllers.Entities;
using ILogger = Serilog.ILogger;
namespace Recipes.Service.Controllers;

[ApiController]
[Route("users")]
public class UsersController : ControllerBase
{
    private readonly IUsersProvider _usersProvider;
    private readonly IUsersManager _usersManager;
    private readonly ILogger _logger;

    public UsersController(IUsersProvider usersProvider, IUsersManager usersManager,
        ILogger logger)
    {
        _usersProvider = usersProvider;
        _usersManager = usersManager;
        _logger = logger;
    }

    /// <summary>Список пользователей</summary>
    [HttpGet]
    public IActionResult GetUsers()
    {
        var users = _usersProvider.GetUsers();
        return Ok(users.ToList());
    }

    /// <summary>Профиль пользователя</summary>
    [HttpGet("{id:guid}")]
    public IActionResult GetUserInfo(Guid id)
    {
        try
        {
            var user = _usersProvider.GetUserInfo(id);
            return Ok(user);
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }

    /// <summary>Назначить роль</summary>
    [HttpPut("{id:guid}/roles")]
    public IActionResult AssignRole(Guid id, [FromBody] AssignRoleRequest request)
    {
        try
        {
            _usersManager.AssignRole(request.AdminId, id, request.Role);
            return Ok();
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }

    /// <summary>Удалить пользователя</summary>
    [HttpDelete("{id:guid}")]
    public IActionResult DeleteUser(Guid id, [FromQuery] Guid adminId)
    {
        try
        {
            _usersManager.DeleteUser(adminId, id);
            return Ok();
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }
}