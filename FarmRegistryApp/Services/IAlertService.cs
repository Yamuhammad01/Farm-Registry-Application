namespace FarmRegistryApp.Services;

public interface IAlertService : ISingleton
{
    Task ShowAlertAsync(string title, string message, string okText = "OK");
    Task<bool> ShowConfirmAsync(string title, string message, string confirmText = "OK", string cancelText = "Cancel");
}
