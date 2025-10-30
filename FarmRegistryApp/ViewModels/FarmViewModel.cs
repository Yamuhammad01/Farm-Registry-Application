using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmRegistryApp.Model;
using FarmRegistryApp.Services;
namespace FarmRegistryApp.ViewModels;

public partial class FarmViewModel(IAlertService alertService) : BaseViewModel

{
    [ObservableProperty] string name = string.Empty;
    [ObservableProperty] string? description;
    [ObservableProperty] decimal? hecter;
    [ObservableProperty] string item = string.Empty;
    [ObservableProperty] string? state;
    [ObservableProperty] string? lga;
    [ObservableProperty] string? ward;
    [ObservableProperty] string? address;
    [ObservableProperty] DateOnly? startDate;
    [ObservableProperty] DateOnly? endDate;
    [ObservableProperty] string farmerId = string.Empty;

    public Farm OriginalData { get; private set; }

    public void LoadFarm(Farm farmer)
    {
        OriginalData = farmer;

        Name = farmer.Name;
        Ward = farmer.Ward;
        Item = farmer.Items;
        Description = farmer.Description;
        Hecter = farmer.Hecter;
        Address = farmer.Address;
        Lga = farmer.Lga;
    }
    [RelayCommand]
    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(item))
        {
            await alertService.ShowAlertAsync("Validation", "Name and Seed are required.", "OK");
            return;
        }

        var farm = new
        {
            Name,
            Description,
            Hecter,
            Item,
            State,
            Lga,
            Ward,
            Address,
            startDate,
            endDate,
            FarmerId
        };

        // TODO: Save to database or send to API
        await Shell.Current.DisplayAlert("Success", "Farm registered.", "OK");

        // Optional: Reset form
        Name = item = FarmerId = string.Empty;
        Description = State = Lga = Ward = null;
        Hecter = null;
        startDate = endDate = null;
    }

    [RelayCommand]
    private async Task UpdateAsync()
    {
        if (string.IsNullOrWhiteSpace(Name) || string.IsNullOrWhiteSpace(item))
        {
            await alertService.ShowAlertAsync("Validation", "Name and Item are required.", "OK");
            return;
        }

        OriginalData.Name = Name;
        OriginalData.Description = Description;
        OriginalData.Hecter = Hecter;
        OriginalData.Items = item;
        OriginalData.StartDate = startDate;
        OriginalData.EndDate = endDate;
        OriginalData.State = State;
        OriginalData.Lga = Lga;
        OriginalData.Ward = Ward;
        OriginalData.Address = Address;
        OriginalData.FarmerId = FarmerId;


        // TODO: Save to database or send to API
        await Shell.Current.DisplayAlert("Success", "Update successfully.", "OK");

        // Optional: Reset form
        Name = Item = FarmerId = string.Empty;
        Description = State = Lga = Ward = null;
        Hecter = null;
        StartDate = EndDate = null;
    }

}
