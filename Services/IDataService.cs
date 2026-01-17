using SubsTracker.Models;

namespace SubsTracker.Services;

/// <summary>
/// Interface for data persistence operations.
/// Following Interface Segregation Principle (ISP) from SOLID.
/// </summary>
public interface IDataService
{
    /// <summary>
    /// Gets all subscriptions.
    /// </summary>
    Task<IEnumerable<Subscription>> GetAllAsync();

    /// <summary>
    /// Gets a subscription by its ID.
    /// </summary>
    Task<Subscription?> GetByIdAsync(Guid id);

    /// <summary>
    /// Adds a new subscription.
    /// </summary>
    Task<Subscription> AddAsync(Subscription subscription);

    /// <summary>
    /// Updates an existing subscription.
    /// </summary>
    Task<Subscription> UpdateAsync(Subscription subscription);

    /// <summary>
    /// Deletes a subscription by its ID.
    /// </summary>
    Task<bool> DeleteAsync(Guid id);

    /// <summary>
    /// Gets subscriptions that are due for renewal within the specified days.
    /// </summary>
    Task<IEnumerable<Subscription>> GetUpcomingRenewalsAsync(int withinDays);
}
