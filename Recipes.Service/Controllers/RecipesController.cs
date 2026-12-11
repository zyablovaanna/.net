using AutoMapper;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Recipes.BL.Recipes;
using Recipes.BL.Recipes.Entities;
using Recipes.Service.Controllers.Entities;
using ILogger = Serilog.ILogger;
namespace Recipes.Service.Controllers;

[ApiController]
[Route("recipes")]
public class RecipesController : ControllerBase
{
    private readonly IRecipesProvider _recipesProvider;
    private readonly IRecipesManager _recipesManager;
    private readonly IMapper _mapper;
    private readonly ILogger _logger;

    public RecipesController(IRecipesProvider recipesProvider, IRecipesManager recipesManager,
        IMapper mapper, ILogger logger)
    {
        _recipesProvider = recipesProvider;
        _recipesManager = recipesManager;
        _mapper = mapper;
        _logger = logger;
    }

    /// <summary>Лента опубликованных рецептов с фильтрами</summary>
    [AllowAnonymous]
    [HttpGet]
    public IActionResult GetRecipes([FromQuery] RecipesFilter filter)
    {
        var recipes = _recipesProvider.GetRecipes(_mapper.Map<RecipesModelFilter>(filter));
        return Ok(new RecipesListResponse { Recipes = recipes.ToList() });
    }

    /// <summary>Полная карточка рецепта</summary>
    [AllowAnonymous]
    [HttpGet("{id:guid}")]
    public IActionResult GetRecipeInfo(Guid id)
    {
        try
        {
            var recipe = _recipesProvider.GetRecipeInfo(id);
            return Ok(recipe);
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }

    /// <summary>Случайный рецепт</summary>
    [HttpGet("random")]
    public IActionResult GetRandomRecipe()
    {
        try
        {
            var recipe = _recipesProvider.GetRandomRecipe();
            return Ok(recipe);
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }

    /// <summary>Мои рецепты</summary>
    [HttpGet("my")]
    public IActionResult GetMyRecipes([FromQuery] Guid userId)
    {
        var recipes = _recipesProvider.GetAuthorRecipes(userId);
        return Ok(new RecipesListResponse { Recipes = recipes.ToList() });
    }

    /// <summary>Создать рецепт</summary>
    [HttpPost]
    public IActionResult CreateRecipe([FromBody] CreateRecipeRequest request)
    {
        try
        {
            var recipe = _recipesManager.CreateRecipe(_mapper.Map<CreateRecipeModel>(request));
            return Ok(recipe);
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }

    /// <summary>Изменить рецепт</summary>
    [HttpPut("{id:guid}")]
    public IActionResult UpdateRecipe(Guid id, [FromBody] UpdateRecipeRequest request)
    {
        try
        {
            var recipe = _recipesManager.UpdateRecipe(id, request.AuthorId, _mapper.Map<UpdateRecipeModel>(request));
            return Ok(recipe);
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }

    /// <summary>Опубликовать рецепт</summary>
    [HttpPut("{id:guid}/publish")]
    public IActionResult PublishRecipe(Guid id, [FromQuery] Guid authorId)
    {
        try
        {
            var recipe = _recipesManager.PublishRecipe(id, authorId);
            return Ok(recipe);
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }

    /// <summary>Удалить рецепт</summary>
    [HttpDelete("{id:guid}")]
    public IActionResult DeleteRecipe(Guid id, [FromQuery] Guid requesterId)
    {
        try
        {
            _recipesManager.DeleteRecipe(id, requesterId);
            return Ok();
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }
}