namespace LoveQ.Pages;

public partial class LoginPage : ContentPage
{
	public LoginPage(PageModels.LoginPageModel viewModel)
	{
		InitializeComponent();
		BindingContext = viewModel;
	}

	private async void OnErrorLabelTapped(object? sender, TappedEventArgs e)
	{
		if (sender is Label label && !string.IsNullOrEmpty(label.Text))
		{
			await Clipboard.SetTextAsync(label.Text);
			await DisplayAlert("Copied", "Error message copied to clipboard", "OK");
		}
	}
}
