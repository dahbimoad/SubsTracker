using SubsTracker.ViewModels;

namespace SubsTracker.Views;

public partial class SubscriptionDetailPage : ContentPage
{
    public SubscriptionDetailPage(SubscriptionDetailViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        
        if (BindingContext is SubscriptionDetailViewModel viewModel)
        {
            viewModel.LoadSubscriptionCommand.Execute(null);
        }
    }
}
