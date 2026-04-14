using Microsoft.Extensions.Logging;

namespace LoveQ.Pages;

public partial class ShowDetailPage : ContentPage
{
    public ShowDetailPage(PageModels.ShowDetailPageModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();

        if (BindingContext is PageModels.ShowDetailPageModel vm)
            vm.LoadEventCommand.Execute(null);
    }
}
