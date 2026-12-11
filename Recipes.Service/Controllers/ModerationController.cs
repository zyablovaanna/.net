using Microsoft.AspNetCore.Mvc;
using Recipes.BL.Moderation;
using Recipes.Service.Controllers.Entities;
using ILogger = Serilog.ILogger;
namespace Recipes.Service.Controllers;

[ApiController]
[Route("moderation")]
public class ModerationController : ControllerBase
{
    private readonly IModerationProvider _moderationProvider;
    private readonly IModerationManager _moderationManager;
    private readonly ILogger _logger;

    public ModerationController(IModerationProvider moderationProvider, IModerationManager moderationManager,
        ILogger logger)
    {
        _moderationProvider = moderationProvider;
        _moderationManager = moderationManager;
        _logger = logger;
    }

    /// <summary>Рецепты на модерацию</summary>
    [HttpGet("recipes")]
    public IActionResult GetRecipesForModeration()
    {
        var recipes = _moderationProvider.GetRecipesForModeration();
        return Ok(new RecipesListResponse { Recipes = recipes.ToList() });
    }

    /// <summary>Принять решение по модерации</summary>
    [HttpPost("decisions")]
    public IActionResult CreateDecision([FromBody] DecisionRequest request)
    {
        try
        {
            var decision = _moderationManager.CreateDecision(request.ModeratorId, request.RecipeId, request.Status, request.Comment);
            return Ok(decision);
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }
}