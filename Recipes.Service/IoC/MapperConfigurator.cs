using Recipes.BL.Mapper;

namespace Recipes.Service.IoC;

public static class MapperConfigurator
{
    public static void ConfigureServices(IServiceCollection services)
    {
        services.AddAutoMapper(
            config => { },                    
            new[]                               
            {
                typeof(MapperConfigurator).Assembly,   
                typeof(RecipesBLProfile).Assembly      
            });
    }
}