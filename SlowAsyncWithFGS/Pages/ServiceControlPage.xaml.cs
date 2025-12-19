using SlowAsyncWithFGS.ViewModels;

namespace SlowAsyncWithFGS.Pages;

public partial class ServiceControlPage : ContentPage
{
    public ServiceControlPage(ServiceControlViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}
