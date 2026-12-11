using AutoMapper;  
using Microsoft.AspNetCore.Mvc;
using Recipes.BL.Appeals;
using Recipes.BL.Appeals.Entities;
using Recipes.Service.Controllers.Entities;
using Recipes.Service.Data.Enums;
using ILogger = Serilog.ILogger;
namespace Recipes.Service.Controllers;

[ApiController]
[Route("appeals")]
public class AppealsController : ControllerBase
{
    private readonly IAppealsProvider _appealsProvider;
    private readonly IAppealsManager _appealsManager;
    private readonly ILogger _logger;

    public AppealsController(IAppealsProvider appealsProvider, IAppealsManager appealsManager,
        ILogger logger)
    {
        _appealsProvider = appealsProvider;
        _appealsManager = appealsManager;
        _logger = logger;
    }

    /// <summary>Список обращений</summary>
    [HttpGet]
    public IActionResult GetAppeals([FromQuery] StatusAppeal? status)
    {
        var appeals = _appealsProvider.GetAppeals(status);
        return Ok(appeals.ToList());
    }

    /// <summary>Мои обращения</summary>
    [HttpGet("my")]
    public IActionResult GetMyAppeals([FromQuery] Guid senderId)
    {
        var appeals = _appealsProvider.GetMyAppeals(senderId);
        return Ok(appeals.ToList());
    }

    /// <summary>Информация об обращении</summary>
    [HttpGet("{id:guid}")]
    public IActionResult GetAppealInfo(Guid id)
    {
        try
        {
            var appeal = _appealsProvider.GetAppealInfo(id);
            return Ok(appeal);
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }

    /// <summary>Создать обращение</summary>
    [HttpPost]
    public IActionResult Create([FromBody] CreateAppealRequest request)
    {
        try
        {
            var appeal = _appealsManager.CreateAppeal(new CreateAppealModel
            {
                SenderId = request.SenderId,
                RecipeId = request.RecipeId,
                Message = request.Message
            });
            return Ok(appeal);
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }

    /// <summary>Ответить на обращение</summary>
    [HttpPut("{id:guid}/reply")]
    public IActionResult Reply(Guid id, [FromBody] ReplyAppealRequest request)
    {
        try
        {
            var appeal = _appealsManager.ReplyToAppeal(id, request.EmployeeId, request.Reply);
            return Ok(appeal);
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }

    /// <summary>Закрыть обращение</summary>
    [HttpPut("{id:guid}/close")]
    public IActionResult Close(Guid id, [FromBody] CloseAppealRequest request)
    {
        try
        {
            var appeal = _appealsManager.CloseAppeal(id, request.EmployeeId);
            return Ok(appeal);
        }
        catch (ArgumentException ex)
        {
            _logger.Error(ex.ToString());
            return BadRequest(ex.Message);
        }
    }
}