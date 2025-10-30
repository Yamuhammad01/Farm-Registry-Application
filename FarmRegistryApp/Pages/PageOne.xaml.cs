using FarmRegistryApp.ViewModels;

namespace FarmRegistryApp.Pages;

public partial class PageOne : ContentPage
{
	public PageOne(PageOneViewModel vm)
	{
		InitializeComponent();
		BindingContext= vm;
	}
    private void GoToPage(object? sender, EventArgs e)
    {
        // Logic to navigate or perform action
        Console.WriteLine("GoToPage command triggered");
        _ = App.Current.MainPage.DisplayAlert(title: "PageOne1", message: $"GoToPageOne1 command triggered {BindingContext?.GetType()?.Name}", cancel: "Ok");
        //Shell.Current.GoToAsync(nameof(MainPage));
        Shell.Current.CurrentItem = Shell.Current.Items[0];
    }
}