using FarmRegistryApp.ViewModels;

namespace FarmRegistryApp.Pages;

public partial class UserEditPage : ContentPage
{
	public UserEditPage(UserViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
	}
}