using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Net.Http;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Input;

namespace FarmRegistryApp.ViewModels
{
    public partial class RegisterViewModel : ObservableObject
    {
        private readonly HttpClient _httpClient = new HttpClient();

        // Properties with automatic INotifyPropertyChanged
        [ObservableProperty]
        private string firstName;

        [ObservableProperty]
        private string lastName;

        [ObservableProperty]
        private string email;

        [ObservableProperty]
        private string password;

        [ObservableProperty]
        private string confirmPassword;

        [ObservableProperty]
        private string phoneNumber;

        // Command for registration
        public IAsyncRelayCommand SubmitCommand { get; }

        public RegisterViewModel()
        {
            // Initialize the command
            SubmitCommand = new AsyncRelayCommand(RegisterAsync);
        }

        // Registration logic
        private async Task RegisterAsync()
        {
            var request = new
            {
                FirstName,
                LastName,
                Email,
                Password,
                ConfirmPassword,
                PhoneNumber
            };

            var json = JsonSerializer.Serialize(request);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            try
            {
                var response = await _httpClient.PostAsync(
                    "https://localhost:7167/api/Auth/customer/register",
                    content
                );

                if (response.IsSuccessStatusCode)
                {
                    await App.Current.MainPage.DisplayAlert("Success", "Account created!", "OK");
                }
                else
                {
                    await App.Current.MainPage.DisplayAlert("Error", "Failed to register", "OK");
                }
            }
            catch (HttpRequestException ex)
            {
                await App.Current.MainPage.DisplayAlert("Error", $"Network error: {ex.Message}", "OK");
            }
        }
    }
}
