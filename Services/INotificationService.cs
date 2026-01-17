using SubsTracker.Models;

namespace SubsTracker.Services;

/// <summary>
/// Interface for notification operations.
/// Following Interface Segregation Principle (ISP) from SOLID.
/// </summary>
public interface INotificationService
{
    /// <summary>
    /// Initializes the notification service.
    /// </summary>
    Task InitializeAsync();

    /// <summary>
    /// Schedules notifications for a subscription.
    /// </summary>
    Task ScheduleNotificationAsync(Subscription subscription);

    /// <summary>
    /// Cancels all notifications for a subscription.
    /// </summary>
    Task CancelNotificationAsync(Guid subscriptionId);

    /// <summary>
    /// Reschedules all notifications for all active subscriptions.
    /// </summary>
    Task RescheduleAllNotificationsAsync(IEnumerable<Subscription> subscriptions);

    /// <summary>
    /// Requests notification permissions from the user.
    /// </summary>
    Task<bool> RequestPermissionAsync();
}
