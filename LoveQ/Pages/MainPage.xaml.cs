using LoveQ.Models;
using LoveQ.PageModels;

namespace LoveQ.Pages;

public partial class MainPage : ContentPage
{
	public MainPage(MainPageModel model)
	{
		InitializeComponent();
		BindingContext = model;
	}
}