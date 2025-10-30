using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmRegistryApp.Data;
using FarmRegistryApp.Pages;
using FarmRegistryApp.Services;
using System.ComponentModel.DataAnnotations;

namespace FarmRegistryApp.ViewModels;

public partial class LoginViewModel(IAlertService alertService) : BaseViewModel
{
    [ObservableProperty]
    private string username = string.Empty;

    [ObservableProperty]
    private string password = string.Empty;

    [RelayCommand]
    private async Task LoginAsync()
    {
        if (string.IsNullOrEmpty(Username) || string.IsNullOrEmpty(Password))
        {
            await App.Current.MainPage.DisplayAlert("Error", "Invalid credentials.", "OK");
            return;
        }

        // Simulate API call or credential check (replace with real auth)
        if (Username == "user@example.com" && Password == "password")
        {
            // Store token in SecureStorage for persistence
            await SecureStorage.SetAsync(LoginData.Email.ToString(), Username);

            var window = Application.Current.Windows.FirstOrDefault();
            if (window is not null)
            {
                window.Page = new AppShell();
            }
            //await Shell.Current.GoToAsync(nameof(MainPage));
        }
        else
        {
            await App.Current.MainPage.DisplayAlert("Error", "Invalid credentials.", "OK");
        }
    }

    [RelayCommand]
    private async Task SignUp()
    {
        // Navigate to sign-up page
        await Shell.Current.GoToAsync(nameof(LoginPage));
    }

    [RelayCommand]
    private async Task ShowAlert()
    {
        await alertService.ShowAlertAsync("Hello", "This is an alert!");
    }

    [RelayCommand]
    private async Task ShowConfirm()
    {
        bool confirmed = await alertService.ShowConfirmAsync("Confirm", "Do you want to proceed?");
        if (confirmed)
        {
            // Proceed
        }
    }

    private bool IsValid()
    {
        var validationContext = new ValidationContext(this);
        var results = new List<ValidationResult>();
        return !Validator.TryValidateObject(this, validationContext, results, true);
    }
}
