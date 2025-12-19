using Android.App;
using Android.Content.PM;
using Android.OS;
using CommunityToolkit.Mvvm.Messaging;
using SlowAsyncWithFGS.Messages;

namespace SlowAsyncWithFGS;

[Activity(
    Theme = "@style/Maui.SplashTheme",
    MainLauncher = true,
    Label = "ForegroundServiceDemo",
    Exported = true,
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    public const string ServiceChannelId = "demo_foreground_service_channel";
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        CreateNotificationChannel();
        RegisterMessages();
    }
    
    private void CreateNotificationChannel()
    {
        if (GetSystemService(NotificationService) is not NotificationManager mgr
            || mgr.GetNotificationChannel(ServiceChannelId) != null)
        {
            return;
        }
        
        var channel = new NotificationChannel(ServiceChannelId, "Demo Foreground Service", NotificationImportance.High)
        {
            Description = "Keeps the demo service running"
        };
        
        mgr.CreateNotificationChannel(channel);
    }
    
    private void RegisterMessages()
    {
        WeakReferenceMessenger.Default.Register<StartServiceMessage>(this, StartServiceMessageHandler);
        WeakReferenceMessenger.Default.Register<StopServiceMessage>(this, StopServiceMessageHandler);
    }

    private static void StartServiceMessageHandler(object recipient, StartServiceMessage message)
    {
        AndroidPlatformForegroundServiceController.StartService();
    }

    private static void StopServiceMessageHandler(object recipient, StopServiceMessage message)
    {
        AndroidPlatformForegroundServiceController.StopService();
    }
}
