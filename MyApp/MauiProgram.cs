using CommunityToolkit.Maui;
using epj.RouteGenerator;
using Microsoft.Extensions.Logging;
using MyApp.Repos;
using MyApp.ViewModels;
using MyApp.Views;

namespace MyApp;

[AutoRoutes("Page")]
public static class MauiProgram {
	public static MauiApp CreateMauiApp() {
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.UseMauiCommunityToolkit()
			.ConfigureFonts(fonts => {
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
				fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
			});

		builder.Services
			.AddSingleton<IRecipeRepo, RecipeRepoMock>()
			.AddSingleton<ISettingsRepo, SettingsRepo>()
			.AddSingleton<CategoriesVM>().AddSingleton<CategoriesPage>()
			.AddTransient<RecipesVM>().AddTransient<RecipesPage>()
			.AddTransient<RecipeReadVM>().AddTransient<RecipeReadPage>()
			.AddTransient<RecipeUpdateVM>().AddTransient<RecipeUpdatePage>()
			.AddTransient<RecipeCreateVM>().AddTransient<RecipeCreatePage>()
			.AddSingleton<SearchPage>().AddTransient<SearchVM>()
			.AddSingleton<SettingsVM>().AddSingleton<SettingsPage>();
		Router.RegisterRoutes();

#if DEBUG
		builder.Logging.AddDebug();
#endif

		return builder.Build();
	}
}