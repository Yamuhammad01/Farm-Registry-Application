using CommunityToolkit.Mvvm.ComponentModel;
using System.ComponentModel; // need this using statement
using System.Runtime.CompilerServices; // need this using statement

namespace FarmRegistryApp.ViewModels;

public class BaseViewModel : ObservableObject
{
    //public event PropertyChangedEventHandler? PropertyChanged;

    //protected void OnPropertyChanged([CallerMemberName] string? propertyName = null)
    //{
    //    PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
    //}
}
