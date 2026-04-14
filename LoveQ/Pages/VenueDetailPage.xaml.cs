using LoveQ.PageModels;

namespace LoveQ.Pages;

public partial class VenueDetailPage : ContentPage
{
    public VenueDetailPage(VenueDetailPageModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is VenueDetailPageModel vm)
            vm.LoadVenueCommand.Execute(null);
    }
}
