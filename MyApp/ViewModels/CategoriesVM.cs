using System.Collections.ObjectModel;
using CommunityToolkit.Maui.Core.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyApp.Models;
using MyApp.Repos;

namespace MyApp.ViewModels;

public partial class CategoriesVM : ObservableObject {
	private readonly IRecipeRepo _recipeRepo;

	[ObservableProperty] public required partial ObservableCollection<CategoryModel> Categories { get; set; }

	[ObservableProperty] public partial CategoryModel? Selection { get; set; }

	public CategoriesVM(IRecipeRepo recipeRepo) {
		_recipeRepo = recipeRepo;
		InitAsync().ConfigureAwait(false);
	}
	private async Task InitAsync() {
		Categories = (await _recipeRepo.GetCategories()).ToObservableCollection();
	}
	[RelayCommand]
	private async Task GoToRecipes(CategoryModel category) {
		await Shell.Current.GoToAsync(Routes.RecipesPage, true, new() {
			["Category"] = category
		});
		Selection = null;
	}
	[RelayCommand]
	private async Task GoToRecipeCreate() {
		await Shell.Current.GoToAsync(Routes.RecipeCreatePage, true);
	}
}