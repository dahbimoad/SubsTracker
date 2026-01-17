using SubsTracker.Views;

namespace SubsTracker;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();

        // Register routes for navigation
        Routing.RegisterRoute(nameof(AddEditSubscriptionPage), typeof(AddEditSubscriptionPage));
        Routing.RegisterRoute(nameof(SubscriptionDetailPage), typeof(SubscriptionDetailPage));
    }
}
