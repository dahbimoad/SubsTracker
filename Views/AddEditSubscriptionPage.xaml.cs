using SubsTracker.ViewModels;

namespace SubsTracker.Views;

public partial class AddEditSubscriptionPage : ContentPage
{
    public AddEditSubscriptionPage(AddEditSubscriptionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
