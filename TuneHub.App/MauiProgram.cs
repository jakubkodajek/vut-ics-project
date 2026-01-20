using Microsoft.Extensions.Logging;
using TuneHub.DAL;
using TuneHub.BL;
using Microsoft.EntityFrameworkCore;
namespace TuneHub.App;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
            .ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

        builder.Services
            .AddDALServices()
            .AddBLServices()
            .AddAppServices();

#if DEBUG
        builder.Logging.AddDebug();
#endif

		var app =  builder.Build();

        using var scope = app.Services.CreateScope();
        var factory = scope.ServiceProvider.GetRequiredService<IDbContextFactory<TuneHubDbContext>>();
        using var dbContext = factory.CreateDbContext();
        //dbContext.Database.EnsureDeleted();   // Delete database (tunehub.db)
        dbContext.Database.EnsureCreated();


        return app;
	}
}
