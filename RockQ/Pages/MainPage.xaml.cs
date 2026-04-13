using RockQ.Models;
using RockQ.PageModels;

namespace RockQ.Pages;

public partial class MainPage : ContentPage
{
	public MainPage(MainPageModel model)
	{
		InitializeComponent();
		BindingContext = model;
	}
}