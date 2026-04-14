using LoveQ.PageModels;

namespace LoveQ.Pages;

public partial class VenueListPage : ContentPage
{
	private readonly VenueListPageModel _viewModel;

	public VenueListPage(VenueListPageModel viewModel)
	{
		InitializeComponent();
		_viewModel = viewModel;
		BindingContext = _viewModel;
	}

	protected override async void OnAppearing()
	{
		base.OnAppearing();
		await _viewModel.LoadVenuesCommand.ExecuteAsync(null);
	}
}
