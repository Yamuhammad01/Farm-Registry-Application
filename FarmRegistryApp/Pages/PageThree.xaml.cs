using FarmRegistryApp.ViewModels;

namespace FarmRegistryApp.Pages;

public partial class PageThree : ContentPage
{
	public PageThree(PageThreeViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}