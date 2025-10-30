using FarmRegistryApp.ViewModels;

namespace FarmRegistryApp.Pages;

public partial class FarmersPage : ContentPage
{
	public FarmersPage(FarmersViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        var vm = BindingContext as FarmersViewModel;
        if (vm != null && !vm.Farmers.Any())
            vm.LoadMockFarmers();
    }
}