using CommunityToolkit.Maui;
using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Toolkit.Hosting;
using Microsoft.EntityFrameworkCore;
using LoveQ.Shared.Data;
using LoveQ.PageModels;
using LoveQ.Pages;
using LoveQ.Services;

namespace LoveQ;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit()
			.ConfigureSyncfusionToolkit()
			.ConfigureMauiHandlers(handlers =>
			{
#if WINDOWS
				Microsoft.Maui.Controls.Handlers.Items.CollectionViewHandler.Mapper.AppendToMapping("KeyboardAccessibleCollectionView", (handler, view) =>
				{
					handler.PlatformView.SingleSelectionFollowsFocus = false;
				});

				Microsoft.Maui.Handlers.ContentViewHandler.Mapper.AppendToMapping(nameof(Pages.Controls.CategoryChart), (handler, view) =>
				{
					if (view is Pages.Controls.CategoryChart && handler.PlatformView is Microsoft.Maui.Platform.ContentPanel contentPanel)
					{
						contentPanel.IsTabStop = true;
					}
				});
#endif
			})
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
				fonts.AddFont("SegoeUI-Semibold.ttf", "SegoeSemibold");
				fonts.AddFont("FluentSystemIcons-Regular.ttf", FluentUI.FontFamily);
			});

#if DEBUG
		builder.Logging.AddDebug();
		builder.Services.AddLogging(configure => configure.AddDebug());
#endif

		// Add DbContext
		builder.Services.AddDbContextFactory<LoveQDbContext>(options =>
		{
			options.UseSqlServer("Server=(localdb)\\mssqllocaldb;Database=LoveQ;Trusted_Connection=true");
		});

		// Legacy demo services
		builder.Services.AddSingleton<ProjectRepository>();
		builder.Services.AddSingleton<TaskRepository>();
		builder.Services.AddSingleton<CategoryRepository>();
		builder.Services.AddSingleton<TagRepository>();
		builder.Services.AddSingleton<LoveQ.Data.SeedDataService>();
		builder.Services.AddSingleton<ModalErrorHandler>();
		builder.Services.AddSingleton<MainPageModel>();
		builder.Services.AddSingleton<ProjectListPageModel>();
		builder.Services.AddSingleton<ManageMetaPageModel>();

		// LoveQ Services and Pages
		builder.Services.AddSingleton<ICurrentUserService, CurrentUserService>();
		builder.Services.AddScoped<IShowNavigationService, ShowNavigationService>();

		builder.Services.AddSingleton<LoginPageModel>();
		builder.Services.AddSingleton<LoginPage>();
		builder.Services.AddSingleton<VenueListPageModel>();
		builder.Services.AddSingleton<VenueListPage>();

		builder.Services.AddTransientWithShellRoute<ProjectDetailPage, ProjectDetailPageModel>("project");
		builder.Services.AddTransientWithShellRoute<TaskDetailPage, TaskDetailPageModel>("task");
		builder.Services.AddTransientWithShellRoute<ShowDetailPage, ShowDetailPageModel>("showdetail");
		builder.Services.AddTransientWithShellRoute<VenueDetailPage, VenueDetailPageModel>("venuedetail");
		builder.Services.AddTransientWithShellRoute<AddVenuePage, AddVenuePageModel>("addvenue");
		builder.Services.AddTransientWithShellRoute<AddShowPage, AddShowPageModel>("addshow");
		builder.Services.AddTransientWithShellRoute<ShowQueuePage, ShowQueuePageModel>("showqueue");
		builder.Services.AddTransientWithShellRoute<AddSingerPage, AddSingerPageModel>("addsinger");
		builder.Services.AddTransientWithShellRoute<SingerSongsPage, SingerSongsPageModel>("singersongs");
        return builder.Build();
	}
}
