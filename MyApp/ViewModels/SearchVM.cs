using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyApp.Models;
using MyApp.Repos;

namespace MyApp.ViewModels;

public partial class SearchVM(IRecipeRepo recipeRepo) : ObservableObject {
	private IRecipeRepo _recipeRepo = recipeRepo;
	[ObservableProperty] public partial ObservableCollection<RecipeModel> Results { get; private set; } = [];
	[ObservableProperty] public partial RecipeModel Selection { get; set; }

	[ObservableProperty]
	public partial ObservableCollection<string> Modes { get; private set; } = [
		"Name",
		"Ingredients"
	];

	[ObservableProperty] public partial string Mode { get; set; } = "Name";

	[RelayCommand]
	private static async Task GoToRecipe(RecipeModel recipe) {
		await Shell.Current.GoToAsync(Routes.RecipeReadPage, true, new() {
			["Recipe"] = recipe
		});
	}

	[RelayCommand]
	private async Task SwitchMode(string mode) {
	}
}