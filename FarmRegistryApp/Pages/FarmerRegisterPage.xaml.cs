using FarmRegistryApp.ViewModels;

namespace FarmRegistryApp.Pages;

public partial class FarmerRegisterPage : ContentPage
{
	public FarmerRegisterPage(FarmerViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}