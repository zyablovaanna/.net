using Recipes.BL.Appeals.Entities;
using Recipes.Service.Data.Enums;

namespace Recipes.BL.Appeals;

public interface IAppealsProvider
{
    IEnumerable<AppealModel> GetAppeals(StatusAppeal? status = null);
    AppealModel GetAppealInfo(Guid appealId);
    IEnumerable<AppealModel> GetMyAppeals(Guid senderId);
}