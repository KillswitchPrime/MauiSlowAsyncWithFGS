using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using SlowAsyncWithFGS.Messages;

namespace SlowAsyncWithFGS.ViewModels;

public partial class ServiceControlViewModel : ObservableObject
{
    [ObservableProperty]
    private string _statusText = "Service status: Stopped";

    [ObservableProperty]
    private bool _isRunning;

    [RelayCommand(CanExecute = nameof(CanStart))]
    private void StartService()
    {
        if (IsRunning) return;
        IsRunning = true;
        StatusText = "Service status: Running";
        WeakReferenceMessenger.Default.Send(new StartServiceMessage());
        RefreshCanExecutes();
    }

    [RelayCommand(CanExecute = nameof(CanStop))]
    private void StopService()
    {
        if (!IsRunning) return;
        IsRunning = false;
        StatusText = "Service status: Stopped";
        WeakReferenceMessenger.Default.Send(new StopServiceMessage());
        RefreshCanExecutes();
    }

    private bool CanStart() => !IsRunning;
    private bool CanStop() => IsRunning;

    partial void OnIsRunningChanged(bool value)
    {
        Console.WriteLine("OnIsRunningChanged: " + value);
        RefreshCanExecutes();
    }

    private void RefreshCanExecutes()
    {
        StartServiceCommand.NotifyCanExecuteChanged();
        StopServiceCommand.NotifyCanExecuteChanged();
    }
}
