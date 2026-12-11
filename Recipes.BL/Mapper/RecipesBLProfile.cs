using AutoMapper;
using Data.Entities;
using Recipes.BL.Appeals.Entities;
using Recipes.BL.Helpers;
using Recipes.BL.Ingredients.Entities;
using Recipes.BL.Moderation.Entities;
using Recipes.BL.Ratings.Entities;
using Recipes.BL.Recipes.Entities;
using Recipes.BL.Users.Entities;

namespace Recipes.BL.Mapper;

public class RecipesBLProfile : Profile
{
    public RecipesBLProfile()
    {
        CreateMap<RecipeEntity, RecipeModel>()
            .ForMember(x => x.AuthorName, o => o.MapFrom(s => $"{s.Author.Name} {s.Author.Surname}"))
            .ForMember(x => x.AverageRating, o => o.MapFrom(s => RatingHelper.GetAverageRating(s.Ratings.Select(r => r.Rating))))
            .ForMember(x => x.FavoritesCount, o => o.MapFrom(s => s.Favorites.Count))
            .ForMember(x => x.ModerationDecisions, o => o.Ignore());

        CreateMap<StepEntity, StepModel>();

        CreateMap<CompositionEntity, CompositionModel>()
            .ForMember(x => x.IngredientName, o => o.MapFrom(s => s.Ingredient.Name))
            .ForMember(x => x.IngredientType, o => o.MapFrom(s => s.Ingredient.Type));

        CreateMap<CreateRecipeModel, RecipeEntity>()
            .ForMember(x => x.Id, o => o.Ignore())
            .ForMember(x => x.CreationDate, o => o.Ignore())
            .ForMember(x => x.PublicationDate, o => o.Ignore())
            .ForMember(x => x.Author, o => o.Ignore())
            .ForMember(x => x.Steps, o => o.Ignore())
            .ForMember(x => x.Compositions, o => o.Ignore())
            .ForMember(x => x.Ratings, o => o.Ignore())
            .ForMember(x => x.Favorites, o => o.Ignore());

        CreateMap<CreateStepModel, StepEntity>()
            .ForMember(x => x.Id, o => o.Ignore())
            .ForMember(x => x.Recipe, o => o.Ignore())
            .ForMember(x => x.StepNext, o => o.Ignore())
            .ForMember(x => x.CreationTime, o => o.Ignore())
            .ForMember(x => x.ModificationTime, o => o.Ignore());

        CreateMap<RecipeRatingEntity, RecipeRatingModel>()
            .ForMember(x => x.UserName, o => o.MapFrom(s => $"{s.User.Name} {s.User.Surname}"));

        CreateMap<ModerationDecisionEntity, ModerationDecisionModel>()
            .ForMember(x => x.ModeratorName, o => o.MapFrom(s => $"{s.Moderator.Name} {s.Moderator.Surname}"));

        CreateMap<AppealEntity, AppealModel>()
            .ForMember(x => x.RecipeName, o => o.MapFrom(s => s.Recipe.Name))
            .ForMember(x => x.SenderName, o => o.MapFrom(s => $"{s.Sender.Name} {s.Sender.Surname}"))
            .ForMember(x => x.EmployeeName, o => o.MapFrom(s => s.Employee == null ? null : $"{s.Employee.Name} {s.Employee.Surname}"));

        CreateMap<UserEntity, UserModel>()
            .ForMember(x => x.Age, o => o.MapFrom(s => AgeHelper.GetAge(s.BirthDay)))
            .ForMember(x => x.Roles, o => o.MapFrom(s => s.UserRoles.Select(ur => ur.Role.Name.ToString()).ToList()));

        CreateMap<IngredientEntity, IngredientModel>();
    }
}