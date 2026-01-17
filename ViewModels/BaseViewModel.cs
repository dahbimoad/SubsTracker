using CommunityToolkit.Mvvm.ComponentModel;

namespace SubsTracker.ViewModels;

/// <summary>
/// Base class for all ViewModels providing common functionality.
/// Following Open/Closed Principle (OCP) - open for extension, closed for modification.
/// </summary>
public abstract partial class BaseViewModel : ObservableObject
{
    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsNotBusy))]
    private bool _isBusy;

    [ObservableProperty]
    private string _title = string.Empty;

    public bool IsNotBusy => !IsBusy;

    /// <summary>
    /// Executes an async operation with busy indicator.
    /// </summary>
    protected async Task ExecuteBusyActionAsync(Func<Task> action)
    {
        if (IsBusy)
            return;

        try
        {
            IsBusy = true;
            await action();
        }
        finally
        {
            IsBusy = false;
        }
    }

    /// <summary>
    /// Executes an async operation with busy indicator and returns a result.
    /// </summary>
    protected async Task<T?> ExecuteBusyActionAsync<T>(Func<Task<T>> action)
    {
        if (IsBusy)
            return default;

        try
        {
            IsBusy = true;
            return await action();
        }
        finally
        {
            IsBusy = false;
        }
    }
}
