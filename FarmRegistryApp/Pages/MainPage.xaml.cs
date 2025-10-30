using FarmRegistryApp.ViewModels;

namespace FarmRegistryApp.Pages;

public partial class MainPage : ContentPage
{
    public MainPage(MainViewModel vm)
    {
        InitializeComponent();
        BindingContext=vm;
    }
}
