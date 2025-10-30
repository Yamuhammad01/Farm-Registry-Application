using FarmRegistryApp.Pages;
using FarmRegistryApp.Services;
using FarmRegistryApp.ViewModels;
using System.Reflection;

namespace FarmRegistryApp.Common;

public static class DIRegistrar
{
    public static MauiAppBuilder RegisterServices(this MauiAppBuilder builder)
    {
        var currentAssembly = Assembly.GetExecutingAssembly();
        builder.Services.Scan(scan => scan
            .FromAssemblies(currentAssembly) //Scans the assembly the code is currently running from(typically your main project).
            .AddClasses(classes => classes.AssignableTo<ITransient>())
            .AsImplementedInterfaces()
            .WithTransientLifetime()

            .AddClasses(classes => classes.AssignableTo<IScope>())
            .AsImplementedInterfaces()
            .WithScopedLifetime()

            .AddClasses(classes => classes.AssignableTo<ISingleton>())
            .AsImplementedInterfaces()
            .WithSingletonLifetime()
            );

        return builder;
    }

    public static MauiAppBuilder RegisterViews(this MauiAppBuilder builder)
    {
        var currentAssembly = Assembly.GetExecutingAssembly();

        //register shell
        builder.Services.AddSingleton<AppShell>();

        builder.Services.Scan(scan => scan
            .FromAssemblies(currentAssembly) //Scans the assembly the code is currently running from(typically your main project).
            .AddClasses(classes => classes.AssignableTo<ContentPage>()) 
            .AsSelf()
            .WithTransientLifetime());

        return builder;
    }
    public static MauiAppBuilder RegisterViewModels(this MauiAppBuilder builder)
    {
        var currentAssembly = Assembly.GetExecutingAssembly();
        builder.Services.Scan(scan => scan
            .FromAssemblies(currentAssembly) //Scans the assembly the code is currently running from(typically your main project).
            .AddClasses(classes => classes.AssignableTo<BaseViewModel>())
            .AsSelf()
            .WithTransientLifetime());

        return builder;
    }
}
