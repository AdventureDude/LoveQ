using LoveQ.PageModels;

namespace LoveQ.Pages;

public partial class AddShowPage : ContentPage
{
    public AddShowPage(AddShowPageModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}
