
using CommunityToolkit.Mvvm.Messaging;
using TuneHub.App.Shells;
using TuneHub.App.ViewModels;
using TuneHub.App.Views;

namespace TuneHub.App;
public static class AppInstaller
{
    public static IServiceCollection AddAppServices(this IServiceCollection services)
    {
        services.AddSingleton<AppShell>();

        //services.AddViews();
        //services.AddViewModels();
        services.AddTransient<MainPage>();
        services.AddTransient<MainPageViewModel>();

        return services;
    }
}
