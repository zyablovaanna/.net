using AutoMapper;
using Context.Context;
using Microsoft.EntityFrameworkCore;
using Recipes.BL.Appeals.Entities;
using Recipes.Service.Data.Enums;

namespace Recipes.BL.Appeals;

public class AppealsProvider : IAppealsProvider
{
    private readonly IDbContextFactory<RecipesContext> _dbContextFactory;
    private readonly IMapper _mapper;

    public AppealsProvider(IDbContextFactory<RecipesContext> dbContextFactory, IMapper mapper)
    {
        _dbContextFactory = dbContextFactory;
        _mapper = mapper;
    }

    public IEnumerable<AppealModel> GetAppeals(StatusAppeal? status = null)
    {
        using var db = _dbContextFactory.CreateDbContext();
        var query = db.Appeals.Include(x => x.Sender).Include(x => x.Employee).Include(x => x.Recipe).AsQueryable();
        if (status != null) query = query.Where(x => x.StatusAppeal == status);
        return _mapper.Map<List<AppealModel>>(query.ToList());
    }

    public AppealModel GetAppealInfo(Guid appealId)
    {
        using var db = _dbContextFactory.CreateDbContext();
        var appeal = db.Appeals.Include(x => x.Sender).Include(x => x.Employee).Include(x => x.Recipe)
            .FirstOrDefault(x => x.Id == appealId);
        if (appeal is null) throw new ArgumentException("Appeal not found.");
        return _mapper.Map<AppealModel>(appeal);
    }

    public IEnumerable<AppealModel> GetMyAppeals(Guid senderId)
    {
        using var db = _dbContextFactory.CreateDbContext();
        var appeals = db.Appeals.Include(x => x.Sender).Include(x => x.Employee).Include(x => x.Recipe)
            .Where(x => x.Sender.Id == senderId).ToList();
        return _mapper.Map<List<AppealModel>>(appeals);
    }
}