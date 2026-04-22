using System.Collections.ObjectModel;
using CommunityToolkit.Maui.Core.Extensions;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using MyApp.Models;
using MyApp.Repos;

namespace MyApp.ViewModels;

public partial class CategoriesVM : ViewModel {
	private IRecipeRepo _recipeRepo { get; init; }

	[ObservableProperty]
	public partial ObservableCollection<CategoryModel> Categories { get; private set; } =
		recipeRepo.GetCategories().ToObservableCollection();

	[ObservableProperty] public partial CategoryModel? Selection { get; set; }

	public CategoriesVM(IRecipeRepo recipeRepo) : base() {
		_recipeRepo = recipeRepo;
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

	public override Task InitAsync() {
		throw new NotImplementedException();
	}
}