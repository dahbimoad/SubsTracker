using Android.App;
using Android.Content.PM;
using Android.OS;

namespace SubsTracker;

[Activity(Theme = "@style/Maui.SplashTheme", MainLauncher = true, 
    ConfigurationChanges = ConfigChanges.ScreenSize | ConfigChanges.Orientation | 
    ConfigChanges.UiMode | ConfigChanges.ScreenLayout | ConfigChanges.SmallestScreenSize | 
    ConfigChanges.Density)]
public class MainActivity : MauiAppCompatActivity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);
        
        // Create notification channel for Android 8.0+
        CreateNotificationChannel();
    }

    private void CreateNotificationChannel()
    {
        if (Build.VERSION.SdkInt >= BuildVersionCodes.O)
        {
            var channelId = "substracker_reminders";
            var channelName = "Subscription Reminders";
            var channelDescription = "Notifications for subscription and trial reminders";
            var importance = NotificationImportance.High;

            var channel = new NotificationChannel(channelId, channelName, importance)
            {
                Description = channelDescription
            };

            var notificationManager = (NotificationManager?)GetSystemService(NotificationService);
            notificationManager?.CreateNotificationChannel(channel);
        }
    }
}
