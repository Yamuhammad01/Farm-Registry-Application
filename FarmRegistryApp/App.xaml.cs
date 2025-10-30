using FarmRegistryApp.Pages;

namespace FarmRegistryApp;

public partial class App : Application
{
    private readonly LoginPage loginPage;

    public App(LoginPage page)
    {
        InitializeComponent();
        this.loginPage = page;
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        //return new Window(new AppShell());
        return new Window(loginPage);
    }
}