using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace SlowAsyncWithFGS.ViewModels;

public partial class HomeViewModel : ObservableObject
{
    [ObservableProperty]
    private string _welcomeMessage = "Welcome to MAUI Slow Async Task With Foreground Service Demo";

    [ObservableProperty]
    private string _instructionText = "Use the tabs below to navigate or click the button to go to the service control page.";

    [ObservableProperty] private string _backgroundColor = "DarkSlateGray";

    [RelayCommand]
    private async Task NavigateToService()
    {
        await Shell.Current.GoToAsync("//service");
    }

    [RelayCommand]
    private async Task StartSlowAsyncTask()
    {
        // Simulate a slow async task
        await Task.Delay(10000); // 10 seconds
        Console.WriteLine("Slow async task completed.");
        await Shell.Current.GoToAsync("//service");
    }
}

