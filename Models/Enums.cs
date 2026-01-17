namespace SubsTracker.Models;

/// <summary>
/// Represents the billing cycle for a subscription.
/// </summary>
public enum BillingCycle
{
    Weekly,
    Monthly,
    Yearly
}

/// <summary>
/// Represents the available reminder options (days before renewal/trial end).
/// </summary>
public enum ReminderOption
{
    OneDay = 1,
    ThreeDays = 3,
    SevenDays = 7
}
