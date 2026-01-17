using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using SubsTracker.Models;
using SubsTracker.Services;

namespace SubsTracker.ViewModels;

/// <summary>
/// ViewModel for adding and editing subscriptions.
/// Following Single Responsibility Principle (SRP) - manages subscription form.
/// </summary>
[QueryProperty(nameof(SubscriptionId), "Id")]
public partial class AddEditSubscriptionViewModel : BaseViewModel
{
    private readonly IDataService _dataService;
    private readonly INotificationService _notificationService;

    private Guid _subscriptionId;
    private bool _isEditMode;

    [ObservableProperty]
    private string _name = string.Empty;

    [ObservableProperty]
    private string _priceText = string.Empty;

    [ObservableProperty]
    private string _currency = "MAD";

    [ObservableProperty]
    private int _selectedCycleIndex;

    [ObservableProperty]
    private DateTime _startDate = DateTime.Today;

    [ObservableProperty]
    private bool _isFreeTrial;

    [ObservableProperty]
    private string _trialDurationText = "7";

    [ObservableProperty]
    private int _selectedReminderIndex = 1; // Default to 3 days

    [ObservableProperty]
    private bool _notifyEnabled = true;

    [ObservableProperty]
    private string? _notes;

    public List<string> BillingCycles { get; } = ["Weekly", "Monthly", "Yearly"];
    public List<string> ReminderOptions { get; } = ["1 day before", "3 days before", "7 days before"];
    public List<string> Currencies { get; } = ["MAD", "USD", "EUR", "GBP"];

    public DateTime MinDate { get; } = DateTime.Today.AddYears(-5);
    public DateTime MaxDate { get; } = DateTime.Today.AddYears(1);

    public string SubscriptionId
    {
        set
        {
            if (Guid.TryParse(value, out var id))
            {
                _subscriptionId = id;
                _isEditMode = true;
                Title = "Edit Subscription";
                LoadSubscriptionCommand.Execute(null);
            }
        }
    }

    public AddEditSubscriptionViewModel(IDataService dataService, INotificationService notificationService)
    {
        _dataService = dataService;
        _notificationService = notificationService;
        Title = "Add Subscription";
    }

    /// <summary>
    /// Loads an existing subscription for editing.
    /// </summary>
    [RelayCommand]
    private async Task LoadSubscriptionAsync()
    {
        if (!_isEditMode)
            return;

        await ExecuteBusyActionAsync(async () =>
        {
            var subscription = await _dataService.GetByIdAsync(_subscriptionId);
            if (subscription == null)
            {
                await Shell.Current.DisplayAlert("Error", "Subscription not found.", "OK");
                await Shell.Current.GoToAsync("..");
                return;
            }

            Name = subscription.Name;
            PriceText = subscription.Price.ToString("F2");
            Currency = subscription.Currency;
            SelectedCycleIndex = (int)subscription.Cycle;
            StartDate = subscription.StartDate;
            IsFreeTrial = subscription.IsFreeTrial;
            TrialDurationText = subscription.TrialDurationDays.ToString();
            NotifyEnabled = subscription.NotifyEnabled;
            Notes = subscription.Notes;

            SelectedReminderIndex = subscription.ReminderDaysBefore switch
            {
                1 => 0,
                3 => 1,
                7 => 2,
                _ => 1
            };
        });
    }

    /// <summary>
    /// Saves the subscription (add or update).
    /// </summary>
    [RelayCommand]
    private async Task SaveAsync()
    {
        // Validation
        if (string.IsNullOrWhiteSpace(Name))
        {
            await Shell.Current.DisplayAlert("Validation Error", "Please enter a service name.", "OK");
            return;
        }

        if (!decimal.TryParse(PriceText, out var price) || price < 0)
        {
            await Shell.Current.DisplayAlert("Validation Error", "Please enter a valid price.", "OK");
            return;
        }

        if (IsFreeTrial && (!int.TryParse(TrialDurationText, out var trialDays) || trialDays <= 0))
        {
            await Shell.Current.DisplayAlert("Validation Error", "Please enter a valid trial duration.", "OK");
            return;
        }

        await ExecuteBusyActionAsync(async () =>
        {
            var subscription = new Subscription
            {
                Id = _isEditMode ? _subscriptionId : Guid.NewGuid(),
                Name = Name.Trim(),
                Price = price,
                Currency = Currency,
                Cycle = (BillingCycle)SelectedCycleIndex,
                StartDate = StartDate,
                IsFreeTrial = IsFreeTrial,
                TrialDurationDays = int.TryParse(TrialDurationText, out var td) ? td : 7,
                NotifyEnabled = NotifyEnabled,
                ReminderDaysBefore = GetReminderDays(),
                Notes = Notes?.Trim()
            };

            if (_isEditMode)
            {
                await _dataService.UpdateAsync(subscription);
            }
            else
            {
                await _dataService.AddAsync(subscription);
            }

            // Schedule notifications
            if (subscription.NotifyEnabled)
            {
                await _notificationService.ScheduleNotificationAsync(subscription);
            }
            else
            {
                await _notificationService.CancelNotificationAsync(subscription.Id);
            }

            await Shell.Current.GoToAsync("..");
        });
    }

    /// <summary>
    /// Cancels and goes back.
    /// </summary>
    [RelayCommand]
    private async Task CancelAsync()
    {
        await Shell.Current.GoToAsync("..");
    }

    private int GetReminderDays()
    {
        return SelectedReminderIndex switch
        {
            0 => 1,
            1 => 3,
            2 => 7,
            _ => 3
        };
    }
}
