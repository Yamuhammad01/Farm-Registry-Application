using CommunityToolkit.Mvvm.Input;
using FarmRegistryApp.Pages;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace FarmRegistryApp.ViewModels;

public partial class PageOneViewModel : BaseViewModel
{

    [RelayCommand]
    private void Next()
    {
        Shell.Current.GoToAsync(nameof(PageTwo));
    }
    [RelayCommand]
    private void Back()
    {
        Shell.Current.GoToAsync(nameof(MainPage));
    }
}
