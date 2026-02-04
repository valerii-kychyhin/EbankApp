using EbankApp.Views;

namespace EbankApp;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        Routing.RegisterRoute(nameof(SmartIdPage), typeof(SmartIdPage));
        Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
    }
}
