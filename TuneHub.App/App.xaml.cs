using TuneHub.App.Views;
using TuneHub.App.ViewModels;
using TuneHub.App.Shells;

namespace TuneHub.App;

public partial class App : Application
{
    public App(IServiceProvider serviceProvider)
    {
        InitializeComponent();

        MainPage = serviceProvider.GetRequiredService<MainPage>();
        //MainPage = new TuneHub.App.Shells.AppShell();
    }
}
