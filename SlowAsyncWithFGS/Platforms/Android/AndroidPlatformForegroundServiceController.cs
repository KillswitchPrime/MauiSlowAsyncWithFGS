using Android.Content;
using Android.OS;
using AndroidX.Core.App;
using Android.App;
using System.Diagnostics.CodeAnalysis;
using Android.Content.PM;

namespace SlowAsyncWithFGS;

public static class AndroidPlatformForegroundServiceController
{
    internal const int ServiceNotificationId = 1001;

    [SuppressMessage("Interoperability", "CA1416:Validate platform compatibility")]
    public static void StartService()
    {
        var context = Android.App.Application.Context;
        
        var intent = new Intent(context, typeof(DemoForegroundService));
        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
        {
            context.StartForegroundService(intent);
        }
        else
        {
            context.StartService(intent);
        }
    }

    public static void StopService()
    {
        var context = Android.App.Application.Context;
        
        var intent = new Intent(context, typeof(DemoForegroundService));
        context.StopService(intent);
    }

    [SuppressMessage("Interoperability", "CA1416:Validate platform compatibility")]
    internal static Notification BuildNotification(Service service)
    {
        var context = service.ApplicationContext ?? throw new InvalidOperationException("ApplicationContext is null");
            
        var pendingIntent = PendingIntent.GetActivity(
            context, 
            0, 
            new Intent(context, typeof(MainActivity)), 
            PendingIntentFlags.Immutable | PendingIntentFlags.UpdateCurrent);
            
        var builder = new NotificationCompat.Builder(context, MainActivity.ServiceChannelId);
        builder.SetContentTitle("Foreground Service Running");
        builder.SetContentText("Demo service is active");
        builder.SetSmallIcon(Android.Resource.Drawable.IcDialogInfo);
        builder.SetOngoing(true);
        builder.SetPriority(NotificationCompat.PriorityHigh);
            
        if (pendingIntent != null)
        {
            builder.SetContentIntent(pendingIntent);
        }
        
        var notification = builder.Build() ?? throw new InvalidOperationException("Failed to build notification");
            
        return notification;
    }
}

[Service(Exported = false, ForegroundServiceType = ForegroundService.TypeDataSync)]
public class DemoForegroundService : Service
{
    CancellationTokenSource? _cts;

    public override StartCommandResult OnStartCommand(Intent? intent, StartCommandFlags flags, int startId)
    {
        var notification = AndroidPlatformForegroundServiceController.BuildNotification(this);
        StartForeground(AndroidPlatformForegroundServiceController.ServiceNotificationId, notification, ForegroundService.TypeDataSync);
        
        if (_cts != null)
        {
            return StartCommandResult.Sticky;
        }
        
        _cts = new CancellationTokenSource();
        Task.Run(async () => await RunAsync(_cts.Token));
        return StartCommandResult.Sticky;
    }

    async Task RunAsync(CancellationToken token)
    {
        while (!token.IsCancellationRequested)
        {
            Android.Util.Log.Info("DemoForegroundService", "Service heartbeat at " + DateTime.UtcNow.ToString("O"));
            try { await Task.Delay(TimeSpan.FromSeconds(30), token); } catch (TaskCanceledException) { }
        }
    }

    public override void OnDestroy()
    {
        _cts?.Cancel();
        _cts = null;
        base.OnDestroy();
    }

    public override IBinder? OnBind(Intent? intent) => null;
}
