using CommunityToolkit.Mvvm.ComponentModel;
using System.Collections.ObjectModel;
using System.Diagnostics;
using CommunityToolkit.Maui.Core.Extensions;
using CommunityToolkit.Mvvm.Input;
using MyApp.Models;
using MyApp.Repos;

namespace MyApp.ViewModels;

[QueryProperty(nameof(Category), nameof(Category))]
public partial class RecipesVM(IRecipeRepo recipeRepo) : ObservableObject {
	[ObservableProperty] public partial CategoryModel? Category { get; private set; }

	[ObservableProperty]
	public partial ObservableCollection<RecipeModel> Recipes { get; private set; } =
		recipeRepo.GetRecipes().Result.ToObservableCollection();

	[ObservableProperty] public partial string? Query { get; set; }

	[ObservableProperty] public partial RecipeModel? Selection { get; set; }

	[RelayCommand]
	private Task QueryChanged() {
		try {
			Debug.WriteLine($"Query changed to: {Query}!");
			return Task.CompletedTask;
		}
		catch (Exception exception) {
			return Task.FromException(exception);
		}
	}

	[RelayCommand]
	private async Task GoToRecipeRead(RecipeModel recipe) {
		await Shell.Current.GoToAsync(Routes.RecipeReadPage, true, new() {
			["Recipe"] = recipe
		});
		Selection = null;
	}
}