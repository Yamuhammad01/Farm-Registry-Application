using FarmRegistryApp.Common;

namespace FarmRegistryApp.Pages;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        this.RegisterRoutes();
        //RouteRegistrar.RegisterRoutes(typeof(AppShell).Assembly);
    }
}
