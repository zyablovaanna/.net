using Context.Context;
using Microsoft.EntityFrameworkCore;

namespace Recipes.Service.IoC;

public static class DbContextConfigurator
{
    public static void ConfigureService(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContextFactory<RecipesContext>(options =>
        {
            options.UseNpgsql(configuration.GetConnectionString("DefaultConnection"));
        }, ServiceLifetime.Scoped);
    }

    public static void ConfigureApplication(IApplicationBuilder app)
    {
        using var scope = app.ApplicationServices.CreateScope();
        var contextFactory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<RecipesContext>>();
        using var context = contextFactory.CreateDbContext();
        context.Database.Migrate(); // применяет миграции при старте
        DbSeeder.Seed(context);     // тестовые роли и пользователи
    }
}