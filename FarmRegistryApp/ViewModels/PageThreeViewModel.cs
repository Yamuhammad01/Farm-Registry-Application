using CommunityToolkit.Mvvm.Input;
using FarmRegistryApp.Pages;

namespace FarmRegistryApp.ViewModels;

public partial class PageThreeViewModel : BaseViewModel
{

    [RelayCommand]
    private void Next()
    {
        Shell.Current.GoToAsync(nameof(MainPage));
    }
    [RelayCommand]
    private void Back()
    {
        Shell.Current.GoToAsync(nameof(PageTwo));
    }
}
