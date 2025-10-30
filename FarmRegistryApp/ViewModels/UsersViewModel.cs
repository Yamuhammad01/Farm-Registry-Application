using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmRegistryApp.Model;
using FarmRegistryApp.Pages;
using FarmRegistryApp.Services;
using System.Collections.ObjectModel;

namespace FarmRegistryApp.ViewModels;

public partial class UsersViewModel(IAlertService alertService) : BaseViewModel
{
    [ObservableProperty] string firstName = string.Empty;
    [ObservableProperty] string lastName = string.Empty;
    [ObservableProperty] string? middleName;
    [ObservableProperty] string email = string.Empty;
    [ObservableProperty] string password = string.Empty;
    [ObservableProperty] string confirmPassword = string.Empty;
    [ObservableProperty] string phoneNumber = string.Empty;
    [ObservableProperty] string gender = string.Empty;
    [ObservableProperty] string religion = string.Empty;
    [ObservableProperty] string? address;
    [ObservableProperty] string? role;
    [ObservableProperty] string bVN;
    [ObservableProperty] string nIN;
    [ObservableProperty] string? userImage;
    [ObservableProperty] string? fingerPrint;
    [ObservableProperty] string? fingerPrint1;

    private List<User> _allUsers;

    [ObservableProperty] string searchQuery;

    [ObservableProperty] ObservableCollection<User> users = new();

    [RelayCommand]
    async Task Edit(User user)
    {
        var viewModel = new UserViewModel(alertService);
        viewModel.LoadUser(user);

        var editPage = new UserEditPage(viewModel);

        await Shell.Current.Navigation.PushAsync(editPage);
    }

    partial void OnSearchQueryChanged(string value) => ApplyFilter();

    private void ApplyFilter()
    {
        var filtered = string.IsNullOrWhiteSpace(SearchQuery)
            ? _allUsers
            : _allUsers.Where(u =>
                (u.LastName?.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (u.Email?.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (u.Role?.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();

        Users = new ObservableCollection<User>(filtered);
    }

    public void LoadMockUsers()
    {
        Users.Clear();
         var user1= new User
            {
                FirstName = "John", LastName = "Doe", MiddleName = "A.",
                BVN = "1234567890", NIN = "NIN001",
                Email = "jane.doe@example.com", PhoneNumber = "08012345678",
                Gender = "Female", Religion = "Christianity",
                Address = "123 Main Street", Role = "Admin", Password = "Password123"
            };
           var user2= new User
            {
                FirstName = "James", LastName = "Smith", MiddleName = null,
                BVN = "2345678901", NIN = "NIN002",
                Email = "john.smith@example.com", PhoneNumber = "08087654321",
                Gender = "Male", Religion = "Islam",
                Address = "456 Side Street", Role = "User", Password = "Password123"
            };
            var user3= new User
            {
                FirstName = "Joy",
                LastName = "Lee",
                MiddleName = "B.",
                BVN = "3456789012",
                NIN = "NIN003",
                Email = "alice.lee@example.com",
                PhoneNumber = "08055555555",
                Gender = "Female",
                Religion = "Christianity",
                Address = "789 Third Ave",
                Role = "Manager",
                Password = "Password123"
            };
        _allUsers = [user1,user2,user3];
        Users.Add(user1);
        Users.Add(user2);
        Users.Add(user3);
    }
}
