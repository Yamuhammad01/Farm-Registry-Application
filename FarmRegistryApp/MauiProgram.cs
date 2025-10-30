using CommunityToolkit.Maui;
using FarmRegistryApp.Common;
using FarmRegistryApp.Pages;
using FarmRegistryApp.ViewModels;
using Microsoft.Extensions.Logging;

namespace FarmRegistryApp
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("OpenSans-Light.ttf", "OpenSansLight");
                });

            builder.RegisterViewModels();
            builder.RegisterViews();
            builder.RegisterServices();
            //builder.Services.AddTransient<MainPageViewModel>();
            //builder.Services.AddTransient<PageOneViewModel>();
            //builder.Services.AddTransient<PageTwoViewModel>();
            //builder.Services.AddTransient<PageThreeViewModel>();

            //builder.Services.AddSingleton<AppShell>();
            //builder.Services.AddTransient<MainPage>();
            //builder.Services.AddTransient<PageOne>();
            //builder.Services.AddTransient<PageTwo>();
            //builder.Services.AddTransient<PageThree>();

#if DEBUG
            builder.Logging.AddDebug();
#endif
            Startup.ServiceProvider= builder.Services.BuildServiceProvider();
            return builder.Build();
        }
    }
}
