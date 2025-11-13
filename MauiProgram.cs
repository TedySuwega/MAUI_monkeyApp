namespace MonkeyApp;

using DotNet.Meteor.HotReload.Plugin;
using Microsoft.Extensions.Logging;
using MonkeyApp.Services;
using MonkeyApp.ViewModel;
using MonkeyApp.Views;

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

#if DEBUG
        builder.EnableHotReload();
        builder.Logging.AddDebug();
#endif
        builder.Services.AddSingleton<MonkeyService>();
        builder.Services.AddSingleton<MonkeyViewModel>();
        builder.Services.AddSingleton<MainPage>();
        return builder.Build();
    }
}
