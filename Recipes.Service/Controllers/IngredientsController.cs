using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Recipes.BL.Ingredients;
using Recipes.Service.Controllers.Entities;
using ILogger = Serilog.ILogger;
namespace Recipes.Service.Controllers;

[ApiController]
[Route("ingredients")]
public class IngredientsController : ControllerBase
{
    private readonly IIngredientsProvider _ingredientsProvider;
    private readonly IIngredientsManager _ingredientsManager;
    private readonly ILogger _logger;

    public IngredientsController(IIngredientsProvider ingredientsProvider, IIngredientsManager ingredientsManager,
        ILogger logger)
    {
        _ingredientsProvider = ingredientsProvider;
        _ingredientsManager = ingredientsManager;
        _logger = logger;
    }

    /// <summary>Список ингредиентов</summary>
    [AllowAnonymous]
    [HttpGet]
    public IActionResult GetIngredients()
    {
        var ingredients = _ingredientsProvider.GetIngredients();
        return Ok(ingredients.ToList());
    }

    /// <summary>Добавить ингредиент</summary>
    [HttpPost]
    public IActionResult Add([FromBody] AddIngredientRequest request)
    {
        try
        {
            var ingredient = _ingredientsManager.AddIngredient(request.Name, request.Type);
            return Ok(ingredient);
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }
}