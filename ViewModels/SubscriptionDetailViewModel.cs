using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SubsTracker.Models;
using SubsTracker.Services;
using SubsTracker.Views;

namespace SubsTracker.ViewModels;

/// <summary>
/// ViewModel for the subscription detail page.
/// Following Single Responsibility Principle (SRP) - manages subscription detail display.
/// </summary>
[QueryProperty(nameof(SubscriptionId), "Id")]
public partial class SubscriptionDetailViewModel : BaseViewModel
{
    private readonly IDataService _dataService;
    private readonly INotificationService _notificationService;

    [ObservableProperty]
    private Subscription? _subscription;

    [ObservableProperty]
    private bool _notifyEnabled;

    private Guid _subscriptionId;

    public string SubscriptionId
    {
        set
        {
            if (Guid.TryParse(value, out var id))
            {
                _subscriptionId = id;
                LoadSubscriptionCommand.Execute(null);
            }
        }
    }

    public SubscriptionDetailViewModel(IDataService dataService, INotificationService notificationService)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        Title = "Details";
    }

    /// <summary>
    /// Loads the subscription details.
    /// </summary>
    [RelayCommand]
    private async Task LoadSubscriptionAsync()
    {
        await ExecuteBusyActionAsync(async () =>
        {
            Subscription = await _dataService.GetByIdAsync(_subscriptionId);
            if (Subscription == null)
            {
                await Shell.Current.DisplayAlert("Error", "Subscription not found.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            Title = Subscription.Name;
            NotifyEnabled = Subscription.NotifyEnabled;
        });
    }

    /// <summary>
    /// Navigates to edit the subscription.
    /// </summary>
    [RelayCommand]
    private async Task EditAsync()
    {
        if (Subscription == null)
            return;

        await Shell.Current.GoToAsync($"{nameof(AddEditSubscriptionPage)}?Id={Subscription.Id}");
    }

    /// <summary>
    /// Deletes the subscription.
    /// </summary>
    [RelayCommand]
    private async Task DeleteAsync()
    {
        if (Subscription == null)
            return;

        var confirm = await Shell.Current.DisplayAlert(
            "Delete Subscription",
            $"Are you sure you want to delete '{Subscription.Name}'?",
            "Delete",
            "Cancel");

        if (!confirm)
            return;

        await ExecuteBusyActionAsync(async () =>
        {
            await _notificationService.CancelNotificationAsync(Subscription.Id);
            await _dataService.DeleteAsync(Subscription.Id);
            await Shell.Current.GoToAsync("..");
        });
    }

    /// <summary>
    /// Toggles notification status for this subscription.
    /// </summary>
    [RelayCommand]
    private async Task ToggleNotificationAsync()
    {
        if (Subscription == null)
            return;

        await ExecuteBusyActionAsync(async () =>
        {
            Subscription.NotifyEnabled = NotifyEnabled;
            await _dataService.UpdateAsync(Subscription);

            if (NotifyEnabled)
            {
                await _notificationService.ScheduleNotificationAsync(Subscription);
            }
            else
            {
                await _notificationService.CancelNotificationAsync(Subscription.Id);
            }
        });
    }
}
