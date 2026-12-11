using Recipes.BL.Appeals.Entities;

namespace Recipes.BL.Appeals;

public interface IAppealsManager
{
    AppealModel CreateAppeal(CreateAppealModel model);
    AppealModel CloseAppeal(Guid appealId, Guid employeeId);
    AppealModel ReplyToAppeal(Guid appealId, Guid employeeId, string reply);
}