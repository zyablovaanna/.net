using Serilog;
using Recipes.Service.IoC;

var configuration = new ConfigurationBuilder()
    .AddJsonFile("appsettings.json", optional: false)
    .Build();

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
SerilogConfigurator.ConfigureService(builder);
SwaggerConfigurator.ConfigureServices(builder.Services);
MapperConfigurator.ConfigureServices(builder.Services);
DbContextConfigurator.ConfigureService(builder.Services, configuration);
ServicesConfigurator.ConfigureService(builder.Services);
// этап 2: AuthorizationConfigurator.ConfigureServices(builder.Services, configuration);

var app = builder.Build();

Log.Information("Starting up");

SerilogConfigurator.ConfigureApplication(app);
SwaggerConfigurator.ConfigureApplication(app);
DbContextConfigurator.ConfigureApplication(app);
// этап 2: AuthorizationConfigurator.ConfigureApplication(app);

app.MapControllers();

app.Run();

public partial class Program { }