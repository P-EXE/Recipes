using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyApp.Models;
using MyApp.Repos;

namespace MyApp.ViewModels;

[QueryProperty(nameof(Recipe), nameof(Recipe))]
public partial class RecipeReadVM : ObservableObject {
	private readonly IRecipeRepo _recipeRepo;
	[ObservableProperty] public partial RecipeModel? Recipe { get; set; }

	public RecipeReadVM(IRecipeRepo recipeRepo) {
		_recipeRepo = recipeRepo;
	}

	[RelayCommand]
	private async Task GoToRecipeUpdate(RecipeModel recipe) =>
		await Shell.Current.GoToAsync(Routes.RecipeUpdatePage, false, new() {
			["Recipe"] = recipe
		});

	[RelayCommand]
	private async Task DeleteRecipe() {
		bool delete = await Shell.Current.CurrentPage.DisplayAlertAsync(
			"Delete?",
			"You are about to delete this recipe.",
			"OK",
			"Cancel");

		if (!delete)
			return;

		await _recipeRepo.RemoveRecipe(Recipe);
		await Shell.Current.GoToAsync("..");
	}
}