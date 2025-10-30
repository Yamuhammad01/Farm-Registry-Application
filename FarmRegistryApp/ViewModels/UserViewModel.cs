using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmRegistryApp.Model;
using FarmRegistryApp.Services;
using System.Collections.ObjectModel;

namespace FarmRegistryApp.ViewModels;


public partial class UserViewModel(IAlertService alertService) : BaseViewModel
{
    // Observable input properties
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

    // Simulate a DB with in-memory collection
    public ObservableCollection<User> Users { get; } = new();

    [ObservableProperty]
    private string selectedGender = string.Empty;

    [ObservableProperty] private string selectedRole = string.Empty;

    public ObservableCollection<string> GenderOptions { get; } = ["Male","Female"];
    public ObservableCollection<string> RoleOptions { get; } = ["Administrator","Data Officer", "Staff"];
    public ObservableCollection<string> ReligionOptions { get; } = ["Islam", "Christianity", "Other"];

    public User OriginalUser { get; private set; }

    public void LoadUser(User user)
    {
        OriginalUser = user;

        LastName = user.LastName;
        MiddleName = user.MiddleName;
        BVN = user.BVN;
        NIN = user.NIN;
        Email = user.Email;
        PhoneNumber = user.PhoneNumber;
        Gender = user.Gender;
        Religion = user.Religion;
        Address = user.Address;
        Role = user.Role;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        // Very basic validation
        if (string.IsNullOrWhiteSpace(FirstName) ||
            string.IsNullOrWhiteSpace(LastName) ||
            string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(BVN) ||
            string.IsNullOrWhiteSpace(NIN) ||
            string.IsNullOrWhiteSpace(Address) ||
            string.IsNullOrWhiteSpace(Gender) ||
            string.IsNullOrWhiteSpace(Religion) ||
            string.IsNullOrWhiteSpace(Password) ||
            string.IsNullOrWhiteSpace(ConfirmPassword))
        {
            await alertService.ShowAlertAsync("Missing Info", "Please fill all required fields.", "OK");
            return;
        }

        if (Password.Equals(ConfirmPassword) == false)
        {
            await alertService.ShowAlertAsync("Error", "Password mismatch.", "OK");
            return;
        }

        //var hashedPassword= 

        var user = new User
        {
            FirstName = FirstName,
            LastName = LastName,
            MiddleName = MiddleName,
            Email = Email,
            Password = Password, // In real apps, hash this!
            PhoneNumber = PhoneNumber,
            Gender = Gender,
            Religion = Religion,
            Address = Address,
            Role = Role,
            BVN = BVN,
            NIN = NIN,
            UserImage = UserImage,
            FingerPrint= FingerPrint,
            FingerPrint1 = FingerPrint1,
            CreatedBy = "SYSTEM",
            CreatedAt = DateTimeOffset.Now,
            IsActive=true
        };

        Users.Add(user);

        await alertService.ShowAlertAsync("Success", "User registered!", "OK");

        // Optionally clear the form
        FirstName = LastName = Email = Password = PhoneNumber = Gender = Role = string.Empty;
        MiddleName = Address = null;
    }
   

    [RelayCommand]
    async Task UpdateAsync()
    {
        if (OriginalUser == null)
        {
            await alertService.ShowAlertAsync("Error", "No user loaded for update.", "OK");
            return;
        }
        if (string.IsNullOrWhiteSpace(FirstName) ||
            string.IsNullOrWhiteSpace(LastName) ||
            string.IsNullOrWhiteSpace(Email) ||
            string.IsNullOrWhiteSpace(BVN) ||
            string.IsNullOrWhiteSpace(NIN) ||
            string.IsNullOrWhiteSpace(Address) ||
            string.IsNullOrWhiteSpace(Gender) ||
            string.IsNullOrWhiteSpace(Religion) ||
            string.IsNullOrWhiteSpace(Password) ||
            string.IsNullOrWhiteSpace(ConfirmPassword))
        {
            await alertService.ShowAlertAsync("Missing Info", "Please fill all required fields.", "OK");
            return;
        }

        if (Password.Equals(ConfirmPassword) == false)
        {
            await alertService.ShowAlertAsync("Error", "Password mismatch.", "OK");
            return;
        }
        // Update original user
        OriginalUser.LastName = LastName;
        OriginalUser.MiddleName = MiddleName;
        OriginalUser.BVN = BVN;
        OriginalUser.NIN = NIN;
        OriginalUser.Email = Email;
        OriginalUser.PhoneNumber = PhoneNumber;
        OriginalUser.Gender = Gender;
        OriginalUser.Religion = Religion;
        OriginalUser.Address = Address;
        OriginalUser.Role = Role;

        await alertService.ShowAlertAsync("Success", "Updated successfully!", "OK");
        // Go back to the list page
        await Shell.Current.GoToAsync("..");
    }

}

