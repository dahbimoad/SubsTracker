using Plugin.LocalNotification;
using SubsTracker.Models;

namespace SubsTracker.Services;

/// <summary>
/// Implementation of INotificationService using Plugin.LocalNotification.
/// Following Single Responsibility Principle (SRP) - handles only notifications.
/// </summary>
public class NotificationService : INotificationService
{
    private const string ChannelId = "substracker_reminders";
    private const string ChannelName = "Subscription Reminders";

    public async Task InitializeAsync()
    {
        await RequestPermissionAsync();
    }

    public async Task<bool> RequestPermissionAsync()
    {
        var result = await LocalNotificationCenter.Current.RequestNotificationPermission();
        return result;
    }

    public async Task ScheduleNotificationAsync(Subscription subscription)
    {
        if (!subscription.NotifyEnabled || !subscription.IsActive)
        {
            return;
        }

        // Cancel existing notifications for this subscription
        await CancelNotificationAsync(subscription.Id);

        var reminderDays = new[] { subscription.ReminderDaysBefore, 1, 0 };
        var notificationBaseId = GetNotificationBaseId(subscription.Id);

        foreach (var (daysBefore, index) in reminderDays.Select((d, i) => (d, i)))
        {
            var notifyDate = subscription.RelevantDate.AddDays(-daysBefore);
            
            // Skip if the notification date is in the past
            if (notifyDate.Date < DateTime.Today)
            {
                continue;
            }

            // Set notification time to 9:00 AM
            var notifyDateTime = notifyDate.Date.AddHours(9);
            
            // If it's today and past 9 AM, schedule for now + 1 minute
            if (notifyDateTime <= DateTime.Now)
            {
                notifyDateTime = DateTime.Now.AddMinutes(1);
            }

            var (title, message) = GetNotificationContent(subscription, daysBefore);

            var notification = new NotificationRequest
            {
                NotificationId = notificationBaseId + index,
                Title = title,
                Description = message,
                Schedule = new NotificationRequestSchedule
                {
                    NotifyTime = notifyDateTime
                },
                Android = new Plugin.LocalNotification.AndroidOption.AndroidOptions
                {
                    ChannelId = ChannelId,
                    Priority = Plugin.LocalNotification.AndroidOption.AndroidPriority.High
                }
            };

            await LocalNotificationCenter.Current.Show(notification);
        }
    }

    public Task CancelNotificationAsync(Guid subscriptionId)
    {
        var baseId = GetNotificationBaseId(subscriptionId);
        
        // Cancel all 3 possible notifications for this subscription
        for (var i = 0; i < 3; i++)
        {
            LocalNotificationCenter.Current.Cancel(baseId + i);
        }

        return Task.CompletedTask;
    }

    public async Task RescheduleAllNotificationsAsync(IEnumerable<Subscription> subscriptions)
    {
        LocalNotificationCenter.Current.CancelAll();

        foreach (var subscription in subscriptions.Where(s => s.IsActive && s.NotifyEnabled))
        {
            await ScheduleNotificationAsync(subscription);
        }
    }

    private static (string Title, string Message) GetNotificationContent(Subscription subscription, int daysBefore)
    {
        if (subscription.IsFreeTrial)
        {
            return daysBefore switch
            {
                0 => ("Trial Ends Today! ⚠️", 
                      $"Your {subscription.Name} free trial ends today. Cancel now to avoid being charged {subscription.FormattedPrice}."),
                1 => ("Trial Ending Tomorrow", 
                      $"Your {subscription.Name} free trial ends tomorrow. You will be charged {subscription.FormattedPrice} if you don't cancel."),
                _ => ("Trial Ending Soon", 
                      $"Your {subscription.Name} free trial ends in {daysBefore} days. Cancel before to avoid being charged {subscription.FormattedPrice}.")
            };
        }

        return daysBefore switch
        {
            0 => ("Renewal Today", 
                  $"{subscription.Name} renews today for {subscription.FormattedPrice}."),
            1 => ("Renewal Tomorrow", 
                  $"{subscription.Name} renews tomorrow for {subscription.FormattedPrice}."),
            _ => ("Renewal Reminder", 
                  $"{subscription.Name} renews in {daysBefore} days for {subscription.FormattedPrice}.")
        };
    }

    private static int GetNotificationBaseId(Guid subscriptionId)
    {
        // Generate a consistent integer ID from the GUID
        return Math.Abs(subscriptionId.GetHashCode()) % 1000000 * 10;
    }
}
