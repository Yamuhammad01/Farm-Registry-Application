using FarmRegistryApp.ViewModels;

namespace FarmRegistryApp.Pages;

public partial class PageTwo : ContentPage
{
	public PageTwo(PageTwoViewModel vm)
	{
		InitializeComponent();
		BindingContext=vm;
	}
}