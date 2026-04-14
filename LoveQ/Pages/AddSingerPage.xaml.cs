using LoveQ.PageModels;

namespace LoveQ.Pages;

public partial class AddSingerPage : ContentPage
{
    public AddSingerPage(AddSingerPageModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}