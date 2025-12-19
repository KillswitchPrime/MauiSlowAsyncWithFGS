using SlowAsyncWithFGS.ViewModels;

namespace SlowAsyncWithFGS.Pages;

public partial class HomePage : ContentPage
{
    public HomePage(HomeViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
    
    private async void Button_OnClicked(object? sender, EventArgs e)
    {
        await Task.Delay(10000);
        var response = await DisplayPromptAsync(
            "Number of pages on the stack", 
            $"Number of pages on the stack: {Navigation.NavigationStack.Count}");
        Console.WriteLine(response);
    }
}
