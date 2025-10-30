namespace FarmRegistryApp.Views;

public partial class CustomAlert : ContentView
{
	public CustomAlert()
	{
		InitializeComponent();
	}
    public static readonly BindableProperty TitleProperty =
        BindableProperty.Create(nameof(Title), typeof(string), typeof(CustomAlert), string.Empty);
    public string Title
    {
        get => (string)GetValue(TitleProperty);
        set => SetValue(TitleProperty, value);
    }

    public static readonly BindableProperty MessageProperty =
        BindableProperty.Create(nameof(Message), typeof(string), typeof(CustomAlert), string.Empty);
    public string Message
    {
        get => (string)GetValue(MessageProperty);
        set => SetValue(MessageProperty, value);
    }

    public static readonly BindableProperty ConfirmTextProperty =
        BindableProperty.Create(nameof(ConfirmText), typeof(string), typeof(CustomAlert), "OK");
    public string ConfirmText
    {
        get => (string)GetValue(ConfirmTextProperty);
        set => SetValue(ConfirmTextProperty, value);
    }

    public static readonly BindableProperty CancelTextProperty =
        BindableProperty.Create(nameof(CancelText), typeof(string), typeof(CustomAlert), "Cancel");
    public string CancelText
    {
        get => (string)GetValue(CancelTextProperty);
        set => SetValue(CancelTextProperty, value);
    }

    // Callback to return result
    public Action<bool> OnConfirmResult { get; set; }

    private void OkButton_Clicked(object sender, EventArgs e)
    {
        IsVisible = false;
        OnConfirmResult?.Invoke(true);
    }

    private void CancelButton_Clicked(object sender, EventArgs e)
    {
        IsVisible = false;
        OnConfirmResult?.Invoke(false);
    }
}