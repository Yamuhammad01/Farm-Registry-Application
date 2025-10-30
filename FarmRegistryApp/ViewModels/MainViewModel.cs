using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmRegistryApp.Pages;
using FarmRegistryApp.Services;

namespace FarmRegistryApp.ViewModels;

public partial class MainViewModel(IAlertService alertService) : BaseViewModel
{
    public int counter = 0;

    [ObservableProperty]
    private bool isRefreshing = false;
    [ObservableProperty]
    private string counterText = "Click me";

    [RelayCommand]
    void Counter()
    {
        counter++;

        if (counter == 1)
            CounterText = $"Clicked {counter} time";
        else
            CounterText = $"Clicked {counter} times";
    }

    [RelayCommand]
    void Next()
    {
        Shell.Current.GoToAsync(nameof(PageOne));
    }
    [RelayCommand]
    void Refresh()
    {
        IsRefreshing = true;
        counter = 0;
        CounterText = "Click me";
        IsRefreshing= false;
    }
}
