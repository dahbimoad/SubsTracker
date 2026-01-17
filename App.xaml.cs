using SubsTracker.Services;

namespace SubsTracker;

public partial class App : Application
{
    public App(INotificationService notificationService)
    {
        InitializeComponent();

        // Initialize notification service
        Task.Run(async () => await notificationService.InitializeAsync());
    }

    protected override Window CreateWindow(IActivationState? activationState)
    {
        return new Window(new AppShell());
    }
}
