using SlowAsyncWithFGS.Pages;

namespace SlowAsyncWithFGS;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        
        Routing.RegisterRoute(nameof(HomePage), typeof(HomePage));
        Routing.RegisterRoute(nameof(ServiceControlPage), typeof(ServiceControlPage));
    }
}
