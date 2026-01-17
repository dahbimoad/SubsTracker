using System.Text.Json;
using SubsTracker.Models;

namespace SubsTracker.Services;

/// <summary>
/// Implementation of IDataService using JSON file storage.
/// Following Single Responsibility Principle (SRP) - handles only data persistence.
/// </summary>
public class DataService : IDataService
{
    private readonly string _filePath;
    private readonly JsonSerializerOptions _jsonOptions;
    private List<Subscription> _subscriptions = [];
    private readonly SemaphoreSlim _semaphore = new(1, 1);

    public DataService()
    {
        _filePath = Path.Combine(FileSystem.AppDataDirectory, "subscriptions.json");
        _jsonOptions = new JsonSerializerOptions
        {
            WriteIndented = true,
            PropertyNameCaseInsensitive = true
        };
    }

    public async Task<IEnumerable<Subscription>> GetAllAsync()
    {
        await LoadDataAsync();
        return _subscriptions
            .Where(s => s.IsActive)
            .OrderBy(s => s.RelevantDate)
            .ToList();
    }

    public async Task<Subscription?> GetByIdAsync(Guid id)
    {
        await LoadDataAsync();
        return _subscriptions.FirstOrDefault(s => s.Id == id);
    }

    public async Task<Subscription> AddAsync(Subscription subscription)
    {
        await _semaphore.WaitAsync();
        try
        {
            await LoadDataAsync();
            
            subscription.Id = Guid.NewGuid();
            subscription.CreatedAt = DateTime.UtcNow;
            subscription.UpdatedAt = DateTime.UtcNow;
            
            _subscriptions.Add(subscription);
            await SaveDataAsync();
            
            return subscription;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<Subscription> UpdateAsync(Subscription subscription)
    {
        await _semaphore.WaitAsync();
        try
        {
            await LoadDataAsync();
            
            var existingIndex = _subscriptions.FindIndex(s => s.Id == subscription.Id);
            if (existingIndex == -1)
            {
                throw new InvalidOperationException($"Subscription with ID {subscription.Id} not found.");
            }

            subscription.UpdatedAt = DateTime.UtcNow;
            _subscriptions[existingIndex] = subscription;
            await SaveDataAsync();
            
            return subscription;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        await _semaphore.WaitAsync();
        try
        {
            await LoadDataAsync();
            
            var subscription = _subscriptions.FirstOrDefault(s => s.Id == id);
            if (subscription == null)
            {
                return false;
            }

            _subscriptions.Remove(subscription);
            await SaveDataAsync();
            
            return true;
        }
        finally
        {
            _semaphore.Release();
        }
    }

    public async Task<IEnumerable<Subscription>> GetUpcomingRenewalsAsync(int withinDays)
    {
        await LoadDataAsync();
        return _subscriptions
            .Where(s => s.IsActive && s.NotifyEnabled && s.DaysUntilRenewal <= withinDays && s.DaysUntilRenewal >= 0)
            .OrderBy(s => s.RelevantDate)
            .ToList();
    }

    private async Task LoadDataAsync()
    {
        if (_subscriptions.Count > 0)
        {
            return;
        }

        if (!File.Exists(_filePath))
        {
            _subscriptions = [];
            return;
        }

        try
        {
            var json = await File.ReadAllTextAsync(_filePath);
            _subscriptions = JsonSerializer.Deserialize<List<Subscription>>(json, _jsonOptions) ?? [];
        }
        catch (Exception)
        {
            _subscriptions = [];
        }
    }

    private async Task SaveDataAsync()
    {
        try
        {
            var json = JsonSerializer.Serialize(_subscriptions, _jsonOptions);
            await File.WriteAllTextAsync(_filePath, json);
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"Error saving data: {ex.Message}");
        }
    }
}
