using CommunityToolkit.Mvvm.Messaging;
using FarmRegistryApp.Custom;

namespace FarmRegistryApp.Services;

public class AlertService : IAlertService
{
    public async Task ShowAlertAsync(string title, string message, string okText = "OK")
    {
        var alertResult = await WeakReferenceMessenger.Default.Send(new ShowAlertMessage
        {
            Title = title,
            Message = message,
            OkText = okText
        }).Response;
    }

    public async Task<bool> ShowConfirmAsync(string title, string message, string confirmText = "OK", string cancelText = "Cancel")
    {
        var confirmResult = await WeakReferenceMessenger.Default.Send(new ConfirmAlertMessage
        {
            Title = title,
            Message = message,
            ConfirmText = confirmText,
            CancelText = cancelText
        }).Response;

        return confirmResult;
    }
}

