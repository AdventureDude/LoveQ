using LoveQ.PageModels;

namespace LoveQ.Pages;

public partial class AddVenuePage : ContentPage
{
    public AddVenuePage(AddVenuePageModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
