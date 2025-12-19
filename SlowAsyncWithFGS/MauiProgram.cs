using SlowAsyncWithFGS.ViewModels;
using SlowAsyncWithFGS.Pages;

namespace SlowAsyncWithFGS;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>();
            // Font configuration removed - add fonts to Resources/Fonts folder if needed
            
        builder.Services.AddSingleton<HomeViewModel>();
        builder.Services.AddSingleton<HomePage>();
        builder.Services.AddTransient<ServiceControlViewModel>();
        builder.Services.AddTransient<ServiceControlPage>();
        return builder.Build();
    }
}