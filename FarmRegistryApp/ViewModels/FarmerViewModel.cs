using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmRegistryApp.Model;
using FarmRegistryApp.Services;
using System.Collections.ObjectModel;

namespace FarmRegistryApp.ViewModels;

public partial class FarmerViewModel(IAlertService alertService) : BaseViewModel
{
    [ObservableProperty] string firstName = string.Empty;
    [ObservableProperty] string lastName = string.Empty;
    [ObservableProperty] string? middleName;
    [ObservableProperty] string? email;
    [ObservableProperty] string phoneNumber = string.Empty;
    [ObservableProperty] string? otherPhoneNumber;
    [ObservableProperty] string bVN;
    [ObservableProperty] string nIN;
    [ObservableProperty] string? gender;
    [ObservableProperty] string? state;
    [ObservableProperty] string? lga;
    [ObservableProperty] string? ward;
    [ObservableProperty] string? address;
    [ObservableProperty] string? religion;
    [ObservableProperty] DateOnly dateOfBirth;
    [ObservableProperty] string? userImage;
    [ObservableProperty] string? fingerPrint;
    [ObservableProperty] string? fingerPrint1;
    [ObservableProperty] string? idCardImage;
    [ObservableProperty] string? idCardNumber;
    [ObservableProperty] string? noKName;
    [ObservableProperty] string? noKPhoneNumber;
    [ObservableProperty] string? noKAddress;
    [ObservableProperty] string? noKRelationship;

    public ObservableCollection<string> GenderOptions { get; } = ["Male", "Female"];
    public ObservableCollection<string> ReligionOptions { get; } = ["Islam", "Christianity", "Other"];

    public Farmer OriginalData { get; private set; }

    public void LoadFarmer(Farmer farmer)
    {
        OriginalData = farmer;

        LastName = farmer.LastName;
        MiddleName = farmer.MiddleName;
        BVN = farmer.BVN;
        NIN = farmer.NIN;
        Email = farmer.Email;
        PhoneNumber = farmer.PhoneNumber;
        Gender = farmer.Gender;
        Religion = farmer.Religion;
        Address = farmer.Address;
        Lga = farmer.Lga;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName) ||
            string.IsNullOrWhiteSpace(PhoneNumber) || string.IsNullOrWhiteSpace(Gender) ||
            string.IsNullOrWhiteSpace(Lga) || string.IsNullOrWhiteSpace(Address) ||
            string.IsNullOrWhiteSpace(Religion) || DateOfBirth.Year==DateTime.Now.Year ||
            DateOfBirth.Month == DateTime.Now.Month || DateOfBirth.Day == DateTime.Now.Day)
        {
            await alertService.ShowAlertAsync("Validation", "First and Last Name are required.", "OK");
            return;
        }

        var data = new Farmer
        {
            FirstName = FirstName,
            LastName = LastName,
            MiddleName = MiddleName,
            Email = Email,
            PhoneNumber = PhoneNumber,
            OtherPhoneNumber = OtherPhoneNumber,
            DateOfBirth = DateOfBirth,
            BVN = bVN,
            NIN = nIN,
            Gender = Gender,
            State = State,
            Lga = Lga,
            Ward = Ward,
            Address = Address,
            Religion = Religion,
            UserImage = UserImage,
            FingerPrint = FingerPrint,
            FingerPrint1 = FingerPrint1,
            IdCardImage = IdCardImage,
            IdCardNumber = IdCardNumber,
            NoKName = NoKName,
            NoKPhoneNumber = NoKPhoneNumber,
            NoKAddress = NoKAddress,
            NoKRelationship = NoKRelationship,
            CreatedBy = "SYSTEM",
            CreatedAt = DateTimeOffset.Now,
        };

        // TODO: Save data to backend or database

        await alertService.ShowAlertAsync("Success", "Farmer info saved.", "OK");

        // Optionally clear form
        FirstName = LastName = string.Empty;
        MiddleName = Email = PhoneNumber = Gender = State = Lga = Ward = Address = null;
    }

    [RelayCommand]
    private async Task UpdateAsync()
    {
        if (string.IsNullOrWhiteSpace(FirstName) || string.IsNullOrWhiteSpace(LastName) ||
            string.IsNullOrWhiteSpace(PhoneNumber) || string.IsNullOrWhiteSpace(Gender) ||
            string.IsNullOrWhiteSpace(Lga) || string.IsNullOrWhiteSpace(Address) ||
            string.IsNullOrWhiteSpace(Religion) || DateOfBirth.Year == DateTime.Now.Year ||
            DateOfBirth.Month == DateTime.Now.Month || DateOfBirth.Day == DateTime.Now.Day)
        {
            await alertService.ShowAlertAsync("Missing Info", "Please fill all required fields.", "OK");
            return;
        }

        OriginalData.LastName = LastName;
        OriginalData.MiddleName = MiddleName;
        OriginalData.BVN = BVN;
        OriginalData.NIN = NIN;
        OriginalData.Email = Email;
        OriginalData.PhoneNumber = PhoneNumber;
        OriginalData.Gender = Gender;
        OriginalData.Religion = Religion;
        OriginalData.Address = Address;
        OriginalData.Lga = Lga;

        // TODO: Save data to backend or database

        await alertService.ShowAlertAsync("Success", "Farmer info saved.", "OK");

        // Optionally clear form
        FirstName = LastName = Gender = PhoneNumber = Lga = Address = string.Empty;
        MiddleName = Email = State = Ward = null;
    }
}