namespace LoveQ.Pages;

public partial class SingerSongsPage : ContentPage
{
    public SingerSongsPage(PageModels.SingerSongsPageModel model)
    {
        InitializeComponent();
        BindingContext = model;
    }
}
