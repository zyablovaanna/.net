using Recipes.BL.Appeals;
using Recipes.BL.Auth;
using Recipes.BL.Favorites;
using Recipes.BL.Ingredients;
using Recipes.BL.Moderation;
using Recipes.BL.Ratings;
using Recipes.BL.Recipes;
using Recipes.BL.Users;

namespace Recipes.Service.IoC;

public static class ServicesConfigurator
{
    public static void ConfigureService(IServiceCollection services)
    {
        services.AddScoped<IAuthProvider, AuthProvider>();

        services.AddScoped<IRecipesProvider, RecipesProvider>();
        services.AddScoped<IRecipesManager, RecipesManager>();

        services.AddScoped<IRatingsProvider, RatingsProvider>();
        services.AddScoped<IRatingsManager, RatingsManager>();

        services.AddScoped<IFavoritesProvider, FavoritesProvider>();
        services.AddScoped<IFavoritesManager, FavoritesManager>();

        services.AddScoped<IAppealsProvider, AppealsProvider>();
        services.AddScoped<IAppealsManager, AppealsManager>();

        services.AddScoped<IModerationProvider, ModerationProvider>();
        services.AddScoped<IModerationManager, ModerationManager>();

        services.AddScoped<IUsersProvider, UsersProvider>();
        services.AddScoped<IUsersManager, UsersManager>();

        services.AddScoped<IIngredientsProvider, IngredientsProvider>();
        services.AddScoped<IIngredientsManager, IngredientsManager>();

        // этап 2 (авторизация): добавим сюда токены-сервисы, если понадобятся
    }
}