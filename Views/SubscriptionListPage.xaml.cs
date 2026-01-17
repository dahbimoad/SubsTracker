using SubsTracker.ViewModels;

namespace SubsTracker.Views;

public partial class SubscriptionListPage : ContentPage
{
    public SubscriptionListPage(SubscriptionListViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        
        if (BindingContext is SubscriptionListViewModel viewModel)
        {
            viewModel.LoadSubscriptionsCommand.Execute(null);
        }
    }
}
