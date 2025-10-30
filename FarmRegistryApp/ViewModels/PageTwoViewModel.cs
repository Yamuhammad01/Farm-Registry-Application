using CommunityToolkit.Mvvm.Input;
using FarmRegistryApp.Pages;

namespace FarmRegistryApp.ViewModels;

public partial class PageTwoViewModel : BaseViewModel
{

    [RelayCommand]
    private void Next()
    {
        Shell.Current.GoToAsync(nameof(PageThree));
    }
    [RelayCommand]
    private void Back()
    {
        Shell.Current.GoToAsync(nameof(PageOne));
    }
}
