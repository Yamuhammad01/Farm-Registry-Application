using FarmRegistryApp.ViewModels;

namespace FarmRegistryApp.Pages;

public partial class FarmerEditPage : ContentPage
{
	public FarmerEditPage(FarmerViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }
}