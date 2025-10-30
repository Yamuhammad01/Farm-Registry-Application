using FarmRegistryApp.ViewModels;

namespace FarmRegistryApp.Pages;

public partial class FarmsPage : ContentPage
{
	public FarmsPage(FarmersViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        var vm = BindingContext as FarmsViewModel;
        if (vm != null && !vm.Farms.Any())
            vm.LoadMockFarms();
    }
}