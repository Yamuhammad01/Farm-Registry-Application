using FarmRegistryApp.ViewModels;

namespace FarmRegistryApp.Pages;

public partial class FarmEditPage : ContentPage
{
	public FarmEditPage(FarmViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }
}