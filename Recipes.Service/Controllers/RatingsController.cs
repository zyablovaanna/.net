using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Recipes.BL.Ratings;
using Recipes.Service.Controllers.Entities;
using ILogger = Serilog.ILogger;
namespace Recipes.Service.Controllers;

[ApiController]
[Route("ratings")]
public class RatingsController : ControllerBase
{
    private readonly IRatingsProvider _ratingsProvider;
    private readonly IRatingsManager _ratingsManager;
    private readonly ILogger _logger;

    public RatingsController(IRatingsProvider ratingsProvider, IRatingsManager ratingsManager,
        ILogger logger)
    {
        _ratingsProvider = ratingsProvider;
        _ratingsManager = ratingsManager;
        _logger = logger;
    }

    /// <summary>Рейтинг рецепта</summary>
    [AllowAnonymous]
    [HttpGet("recipe/{recipeId:guid}")]
    public IActionResult GetRecipeRatings(Guid recipeId)
    {
        var ratings = _ratingsProvider.GetRecipeRatings(recipeId);
        return Ok(ratings.ToList());
    }

    /// <summary>Поставить оценку</summary>
    [HttpPost]
    public IActionResult Rate([FromBody] RateRequest request)
    {
        try
        {
            var rating = _ratingsManager.RateRecipe(request.UserId, request.RecipeId, request.Rating);
            return Ok(rating);
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }
}