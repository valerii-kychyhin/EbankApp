namespace EbankApp.Views;

public partial class LockScreenOverlay : ContentView
{
    public LockScreenOverlay()
    {
        InitializeComponent();
        IsVisible = false;
    }

    public void Show()
    {
        Console.WriteLine("!!!!OVERLAY!!!!: Show");
        IsVisible = true;
        InputTransparent = false;
    }

    public void Hide()
    {
        Console.WriteLine("!!!!OVERLAY!!!!: Hide");
        IsVisible = false;
        InputTransparent = true;
    }
}