using AutoMapper;
using Context.Context;
using Data.Entities;
using Microsoft.EntityFrameworkCore;
using Recipes.BL.Moderation.Entities;
using Recipes.Service.Data.Enums;

namespace Recipes.BL.Moderation;

public class ModerationManager : IModerationManager
{
    private readonly IDbContextFactory<RecipesContext> _dbContextFactory;
    private readonly IMapper _mapper;

    public ModerationManager(IDbContextFactory<RecipesContext> dbContextFactory, IMapper mapper)
    {
        _dbContextFactory = dbContextFactory;
        _mapper = mapper;
    }

    public ModerationDecisionModel CreateDecision(Guid moderatorId, Guid recipeId, StatusDecision status, string? comment)
    {
        if (status == StatusDecision.Received) throw new ArgumentException("Use Approved or Denied.");
        using var db = _dbContextFactory.CreateDbContext();

        var moderator = db.Users.Include(u => u.UserRoles).ThenInclude(ur => ur.Role)
            .FirstOrDefault(u => u.Id == moderatorId);
        if (moderator is null) throw new ArgumentException("Moderator not found.");
        if (!moderator.UserRoles.Any(ur => ur.Role.Name == Role.Moderator || ur.Role.Name == Role.Admin))
            throw new ArgumentException("Only moderators can make decisions.");

        var recipe = db.Recipes.FirstOrDefault(r => r.Id == recipeId);
        if (recipe is null) throw new ArgumentException("Recipe not found.");

        var decision = new ModerationDecisionEntity
        {
            Recipe = recipe,
            Moderator = moderator,
            Comment = comment,
            DecisionDate = DateTime.Now,
            StatusDecision = status
        };
        db.ModerationDecisions.Add(decision);

        if (status == StatusDecision.Denied) recipe.PublicationDate = null;
        if (status == StatusDecision.Approved && recipe.PublicationDate == null) recipe.PublicationDate = DateTime.Now;

        db.SaveChanges();
        return _mapper.Map<ModerationDecisionModel>(decision);
    }
}