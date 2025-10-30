using FarmRegistryApp.ViewModels;

namespace FarmRegistryApp.Pages;

public partial class UsersPage : ContentPage
{
	public UsersPage(UsersViewModel vm)
	{
		InitializeComponent();
		BindingContext = vm;
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();

        var vm = BindingContext as UsersViewModel;
        if (vm != null && !vm.Users.Any())
            vm.LoadMockUsers();
    }
}