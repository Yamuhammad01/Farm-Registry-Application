using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using FarmRegistryApp.Model;
using FarmRegistryApp.Pages;
using FarmRegistryApp.Services;
using System.Collections.ObjectModel;
namespace FarmRegistryApp.ViewModels;

public partial class FarmsViewModel(IAlertService alertService) : BaseViewModel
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

    private List<Farm> _allFarms;

    [ObservableProperty] string searchQuery;

    [ObservableProperty] ObservableCollection<Farm> farms = new();

    [RelayCommand]
    async Task Edit(Farm Farm)
    {
        var viewModel = new FarmViewModel(alertService);
        viewModel.LoadFarm(Farm);

        var editPage = new FarmEditPage(viewModel);

        await Shell.Current.Navigation.PushAsync(editPage);
    }

    partial void OnSearchQueryChanged(string value) => ApplyFilter();

    private void ApplyFilter()
    {
        var filtered = string.IsNullOrWhiteSpace(SearchQuery)
            ? _allFarms
            : _allFarms.Where(u =>
                (u.Name?.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (u.Lga?.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ?? false) ||
                (u.Ward?.Contains(SearchQuery, StringComparison.OrdinalIgnoreCase) ?? false)).ToList();

        Farms = new ObservableCollection<Farm>(filtered);
    }

    public void LoadMockFarms()
    {
        Farms.Clear();
        var farm1= new Farm
            {
                Name = "Farm A",
                Ward = "Ward A",
                Address = "123 Main Street",
                Lga = "Suleja",
            };
            var farm2=new Farm
            {
                Name = "Farm B",
                Ward = "Ward B",
                Address = "123 Main Street",
                Lga = "Suleja",
            };
            var farm3=new Farm
            {
                Name = "Farm C",
                Ward = "Ward C",
                Address = "123 Main Street",
                Lga = "Suleja",
            };
        _allFarms = [farm1, farm2, farm3];
        Farms.Add(farm1);
        Farms.Add(farm2);
        Farms.Add(farm3);
    }
}
