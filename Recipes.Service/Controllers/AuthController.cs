using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Recipes.BL.Auth;
using Recipes.BL.Auth.Entities;
using ILogger = Serilog.ILogger;
namespace Recipes.Service.Controllers;

[ApiController]
[Route("auth")]
public class AuthController : ControllerBase
{
    private readonly IAuthProvider _authProvider;
    private readonly ILogger _logger;

    public AuthController(IAuthProvider authProvider, ILogger logger)
    {
        _authProvider = authProvider;
        _logger = logger;
    }

    /// <summary>Регистрация нового пользователя</summary>
    [AllowAnonymous]
    [HttpPost("register")]
    public async Task<IActionResult> Register([FromBody] RegisterModel model)
    {
        try
        {
            var userId = await _authProvider.RegisterAsync(model);
            return Ok(new { userId });
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }

    /// <summary>Логин, возвращает JWT</summary>
    [AllowAnonymous]
    [HttpPost("login")]
    public async Task<IActionResult> Login([FromBody] LoginModel model)
    {
        try
        {
            var tokens = await _authProvider.LoginAsync(model);
            return Ok(tokens);
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }
}