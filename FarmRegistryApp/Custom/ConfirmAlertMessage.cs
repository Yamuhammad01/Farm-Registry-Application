using CommunityToolkit.Mvvm.Messaging.Messages;

namespace FarmRegistryApp.Custom;

public class ShowAlertMessage : AsyncRequestMessage<bool>
{
    public string Title { get; set; }
    public string Message { get; set; }
    public string OkText { get; set; } = "OK";
}

public class ConfirmAlertMessage : AsyncRequestMessage<bool>
{
    public string Title { get; set; }
    public string Message { get; set; }
    public string ConfirmText { get; set; } = "OK";
    public string CancelText { get; set; } = "Cancel";
}
