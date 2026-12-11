using Microsoft.AspNetCore.Mvc;
using Recipes.BL.Favorites;
using Recipes.Service.Controllers.Entities;
using ILogger = Serilog.ILogger;
namespace Recipes.Service.Controllers;

[ApiController]
[Route("favorites")]
public class FavoritesController : ControllerBase
{
    private readonly IFavoritesProvider _favoritesProvider;
    private readonly IFavoritesManager _favoritesManager;
    private readonly ILogger _logger;

    public FavoritesController(IFavoritesProvider favoritesProvider, IFavoritesManager favoritesManager,
        ILogger logger)
    {
        _favoritesProvider = favoritesProvider;
        _favoritesManager = favoritesManager;
        _logger = logger;
    }

    /// <summary>Моё избранное</summary>
    [HttpGet]
    public IActionResult GetFavorites([FromQuery] Guid userId)
    {
        var favorites = _favoritesProvider.GetFavorites(userId);
        return Ok(new RecipesListResponse { Recipes = favorites.ToList() });
    }

    /// <summary>Добавить в избранное</summary>
    [HttpPost]
    public IActionResult Add([FromBody] FavoriteRequest request)
    {
        try
        {
            _favoritesManager.AddToFavorites(request.UserId, request.RecipeId);
            return Ok();
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }

    /// <summary>Убрать из избранного</summary>
    [HttpDelete("{recipeId:guid}")]
    public IActionResult Remove(Guid recipeId, [FromQuery] Guid userId)
    {
        try
        {
            _favoritesManager.RemoveFromFavorites(userId, recipeId);
            return Ok();
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }
}