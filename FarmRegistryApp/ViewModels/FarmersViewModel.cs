using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmRegistryApp.Model;
using FarmRegistryApp.Pages;
using FarmRegistryApp.Services;
using System.Collections.ObjectModel;

namespace FarmRegistryApp.ViewModels;

public partial class FarmersViewModel(IAlertService alertService) : BaseViewModel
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

    private List<Farmer> _allFarmers;

    [ObservableProperty] string searchQuery;

    [ObservableProperty] ObservableCollection<Farmer> farmers = new();

    [RelayCommand]
    async Task Edit(Farmer farmer)
    {
        var viewModel = new FarmerViewModel(alertService);
        viewModel.LoadFarmer(farmer);

        var editPage = new FarmerEditPage(viewModel);

        await Shell.Current.Navigation.PushAsync(editPage);
    }

    partial void OnSearchQueryChanged(string value) => ApplyFilter();

    private void ApplyFilter()
    {
        var filtered = string.IsNullOrWhiteSpace(SearchQuery)
            ? _allFarmers
            : _allFarmers.Where(u =>
                (u.LastName?.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (u.Email?.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (u.Lga?.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();

        Farmers = new ObservableCollection<Farmer>(filtered);
    }

    public void LoadMockFarmers()
    {
        Farmers.Clear();
        var farmer1= new Farmer
            {
                FirstName = "John", LastName = "Doe", MiddleName = "A.",
                BVN = "1234567890", NIN = "NIN001",
                Email = "jane.doe@example.com", PhoneNumber = "08012345678",
                Gender = "Female", Religion = "Christianity",
                Address = "123 Main Street", Lga = "Suleja", DateOfBirth= new DateOnly(2000,12,31)
            };
        var farmer2 = new Farmer
            {
                FirstName = "James", LastName = "Smith", MiddleName = null,
                BVN = "2345678901", NIN = "NIN002",
                Email = "john.smith@example.com", PhoneNumber = "08087654321",
                Gender = "Male", Religion = "Islam",
                Address = "456 Side Street", Lga = "Mokwa",
                DateOfBirth = new DateOnly(2000, 12, 31)
            };
        var farmer3 = new Farmer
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
                Lga = "Minna",
                DateOfBirth = new DateOnly(2000, 12, 31)
            };
        _allFarmers = [farmer1, farmer2, farmer3];
        Farmers.Add(farmer1);
        Farmers.Add(farmer2);
        Farmers.Add(farmer3);
    }
}
