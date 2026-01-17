using System.Text.Json.Serialization;

namespace SubsTracker.Models;

/// <summary>
/// Represents a subscription or free trial that the user wants to track.
/// </summary>
public class Subscription
{
    /// <summary>
    /// Unique identifier for the subscription.
    /// </summary>
    public Guid Id { get; set; } = Guid.NewGuid();

    /// <summary>
    /// Name of the service (e.g., Netflix, Spotify).
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Price of the subscription per billing cycle.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Currency code (default: MAD).
    /// </summary>
    public string Currency { get; set; } = "MAD";

    /// <summary>
    /// Billing cycle (Weekly, Monthly, Yearly).
    /// </summary>
    public BillingCycle Cycle { get; set; } = BillingCycle.Monthly;

    /// <summary>
    /// Start date of the subscription.
    /// </summary>
    public DateTime StartDate { get; set; } = DateTime.Today;

    /// <summary>
    /// Indicates whether this is a free trial.
    /// </summary>
    public bool IsFreeTrial { get; set; }

    /// <summary>
    /// Duration of the trial in days (only applicable if IsFreeTrial is true).
    /// </summary>
    public int TrialDurationDays { get; set; } = 7;

    /// <summary>
    /// Indicates whether notifications are enabled for this subscription.
    /// </summary>
    public bool NotifyEnabled { get; set; } = true;

    /// <summary>
    /// Number of days before renewal/trial end to send reminder.
    /// </summary>
    public int ReminderDaysBefore { get; set; } = 3;

    /// <summary>
    /// Indicates whether the subscription is currently active.
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// Timestamp when the subscription was created.
    /// </summary>
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Timestamp when the subscription was last updated.
    /// </summary>
    public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

    /// <summary>
    /// Optional notes about the subscription.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Calculates the next billing date based on the start date and billing cycle.
    /// </summary>
    [JsonIgnore]
    public DateTime NextBillingDate => CalculateNextBillingDate();

    /// <summary>
    /// Calculates the trial end date (only applicable if IsFreeTrial is true).
    /// </summary>
    [JsonIgnore]
    public DateTime? TrialEndDate => IsFreeTrial ? StartDate.AddDays(TrialDurationDays) : null;

    /// <summary>
    /// Gets the relevant date (trial end date for trials, next billing date for subscriptions).
    /// </summary>
    [JsonIgnore]
    public DateTime RelevantDate => TrialEndDate ?? NextBillingDate;

    /// <summary>
    /// Calculates the number of days until the next billing or trial end.
    /// </summary>
    [JsonIgnore]
    public int DaysUntilRenewal => (int)Math.Ceiling((RelevantDate - DateTime.Today).TotalDays);

    /// <summary>
    /// Gets a human-readable string for the days remaining.
    /// </summary>
    [JsonIgnore]
    public string DaysRemainingText => DaysUntilRenewal switch
    {
        < 0 => "Overdue",
        0 => "Today",
        1 => "Tomorrow",
        _ => $"in {DaysUntilRenewal} days"
    };

    /// <summary>
    /// Gets the formatted price with currency.
    /// </summary>
    [JsonIgnore]
    public string FormattedPrice => $"{Price:N2} {Currency}";

    /// <summary>
    /// Gets the billing cycle display text.
    /// </summary>
    [JsonIgnore]
    public string CycleText => Cycle switch
    {
        BillingCycle.Weekly => "week",
        BillingCycle.Monthly => "month",
        BillingCycle.Yearly => "year",
        _ => "month"
    };

    /// <summary>
    /// Gets the full price display (e.g., "120.00 MAD/month").
    /// </summary>
    [JsonIgnore]
    public string FullPriceDisplay => $"{FormattedPrice}/{CycleText}";

    /// <summary>
    /// Gets the status display text.
    /// </summary>
    [JsonIgnore]
    public string StatusText => IsFreeTrial
        ? $"Trial ends {DaysRemainingText}"
        : $"Renews {DaysRemainingText}";

    /// <summary>
    /// Calculates the next billing date based on the current date.
    /// </summary>
    private DateTime CalculateNextBillingDate()
    {
        if (IsFreeTrial)
        {
            return StartDate.AddDays(TrialDurationDays);
        }

        var nextDate = StartDate;
        var today = DateTime.Today;

        while (nextDate <= today)
        {
            nextDate = Cycle switch
            {
                BillingCycle.Weekly => nextDate.AddDays(7),
                BillingCycle.Monthly => nextDate.AddMonths(1),
                BillingCycle.Yearly => nextDate.AddYears(1),
                _ => nextDate.AddMonths(1)
            };
        }

        return nextDate;
    }

    /// <summary>
    /// Creates a copy of this subscription.
    /// </summary>
    public Subscription Clone()
    {
        return new Subscription
        {
            Id = Id,
            Name = Name,
            Price = Price,
            Currency = Currency,
            Cycle = Cycle,
            StartDate = StartDate,
            IsFreeTrial = IsFreeTrial,
            TrialDurationDays = TrialDurationDays,
            NotifyEnabled = NotifyEnabled,
            ReminderDaysBefore = ReminderDaysBefore,
            IsActive = IsActive,
            CreatedAt = CreatedAt,
            UpdatedAt = UpdatedAt,
            Notes = Notes
        };
    }
}
