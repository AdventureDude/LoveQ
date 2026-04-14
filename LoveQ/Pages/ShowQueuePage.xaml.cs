using LoveQ.PageModels;

namespace LoveQ.Pages;

public partial class ShowQueuePage : ContentPage
{
    public ShowQueuePage(ShowQueuePageModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ShowQueuePageModel vm)
            vm.LoadQueueCommand.Execute(null);
    }
}
