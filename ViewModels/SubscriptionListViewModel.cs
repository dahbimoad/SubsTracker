using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SubsTracker.Models;
using SubsTracker.Services;
using SubsTracker.Views;

namespace SubsTracker.ViewModels;

/// <summary>
/// ViewModel for the subscription list page.
/// Following Single Responsibility Principle (SRP) - manages subscription list display.
/// </summary>
public partial class SubscriptionListViewModel : BaseViewModel
{
    private readonly IDataService _dataService;
    private readonly INotificationService _notificationService;

    [ObservableProperty]
    private ObservableCollection<Subscription> _subscriptions = [];

    [ObservableProperty]
    private bool _isEmpty;

    public SubscriptionListViewModel(IDataService dataService, INotificationService notificationService)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        Title = "SubsTracker";
    }

    /// <summary>
    /// Loads all subscriptions from the data service.
    /// </summary>
    [RelayCommand]
    private async Task LoadSubscriptionsAsync()
    {
        await ExecuteBusyActionAsync(async () =>
        {
            var subscriptions = await _dataService.GetAllAsync();
            
            Subscriptions.Clear();
            foreach (var subscription in subscriptions)
            {
                Subscriptions.Add(subscription);
            }

            IsEmpty = Subscriptions.Count == 0;

            // Reschedule all notifications
            await _notificationService.RescheduleAllNotificationsAsync(subscriptions);
        });
    }

    /// <summary>
    /// Navigates to the add subscription page.
    /// </summary>
    [RelayCommand]
    private async Task AddSubscriptionAsync()
    {
        await Shell.Current.GoToAsync(nameof(AddEditSubscriptionPage));
    }

    /// <summary>
    /// Navigates to the subscription detail page.
    /// </summary>
    [RelayCommand]
    private async Task ViewSubscriptionAsync(Subscription subscription)
    {
        if (subscription == null)
            return;

        await Shell.Current.GoToAsync($"{nameof(SubscriptionDetailPage)}?Id={subscription.Id}");
    }

    /// <summary>
    /// Deletes a subscription with confirmation.
    /// </summary>
    [RelayCommand]
    private async Task DeleteSubscriptionAsync(Subscription subscription)
    {
        if (subscription == null)
            return;

        var confirm = await Shell.Current.DisplayAlert(
            "Delete Subscription",
            $"Are you sure you want to delete '{subscription.Name}'?",
            "Delete",
            "Cancel");

        if (!confirm)
            return;

        await ExecuteBusyActionAsync(async () =>
        {
            await _notificationService.CancelNotificationAsync(subscription.Id);
            await _dataService.DeleteAsync(subscription.Id);
            Subscriptions.Remove(subscription);
            IsEmpty = Subscriptions.Count == 0;
        });
    }
}
