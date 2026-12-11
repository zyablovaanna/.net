using AutoMapper;
using Context.Context;
using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Recipes.BL.Appeals.Entities;
using Recipes.Service.Data.Enums;

namespace Recipes.BL.Appeals;

public class AppealsManager : IAppealsManager
{
    private readonly IDbContextFactory<RecipesContext> _dbContextFactory;
    private readonly IMapper _mapper;

    public AppealsManager(IDbContextFactory<RecipesContext> dbContextFactory, IMapper mapper)
    {
        _dbContextFactory = dbContextFactory;
        _mapper = mapper;
    }

    public AppealModel CreateAppeal(CreateAppealModel model)
    {
        if (string.IsNullOrWhiteSpace(model.Message)) throw new ArgumentException("Message must not be empty.");
        using var db = _dbContextFactory.CreateDbContext();

        var sender = db.Users.FirstOrDefault(u => u.Id == model.SenderId);
        if (sender is null) throw new ArgumentException("Sender not found.");
        var recipe = db.Recipes.FirstOrDefault(r => r.Id == model.RecipeId);
        if (recipe is null) throw new ArgumentException("Recipe not found.");

        var appeal = new AppealEntity
        {
            Sender = sender,
            Recipe = recipe,
            Message = model.Message,
            CreationDate = DateTime.Now,
            StatusAppeal = StatusAppeal.Received
        };
        db.Appeals.Add(appeal);
        db.SaveChanges();
        return _mapper.Map<AppealModel>(appeal);
    }

    public AppealModel CloseAppeal(Guid appealId, Guid employeeId)
    {
        using var db = _dbContextFactory.CreateDbContext();
        var appeal = GetAppeal(db, appealId);
        if (appeal.StatusAppeal == StatusAppeal.Closed) throw new ArgumentException("Appeal is already closed.");

        appeal.StatusAppeal = StatusAppeal.Closed;
        appeal.ClosingDate = DateTime.Now;
        appeal.Employee = db.Users.First(u => u.Id == employeeId);
        db.SaveChanges();
        return _mapper.Map<AppealModel>(appeal);
    }

    public AppealModel ReplyToAppeal(Guid appealId, Guid employeeId, string reply)
    {
        if (string.IsNullOrWhiteSpace(reply)) throw new ArgumentException("Reply must not be empty.");
        using var db = _dbContextFactory.CreateDbContext();

        var appeal = GetAppeal(db, appealId);
        appeal.Message += $"\n[Reply from support]: {reply}";
        appeal.Employee = db.Users.First(u => u.Id == employeeId);
        db.SaveChanges();
        return _mapper.Map<AppealModel>(appeal);
    }

    private static AppealEntity GetAppeal(RecipesContext db, Guid appealId)
    {
        var appeal = db.Appeals.FirstOrDefault(x => x.Id == appealId);
        if (appeal is null) throw new ArgumentException("Appeal not found.");
        return appeal;
    }
}