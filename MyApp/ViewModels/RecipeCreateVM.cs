using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyApp.Models;
using MyApp.Repos;

namespace MyApp.ViewModels;

public partial class RecipeCreateVM : ObservableObject {
	private readonly IRecipeRepo _recipeRepo;
	[ObservableProperty] public partial bool IsLoading { get; set; }

	#region RecipeModel stuff
	[ObservableProperty] public partial string? Name { get; set; }
	[ObservableProperty] public partial CategoryModel? Category { get; set; }
	[ObservableProperty] public partial ObservableCollection<IngredientModel> Ingredients { get; set; } = [];
	[ObservableProperty] public partial ObservableCollection<IngredientModel> Spices { get; set; } = [];
	[ObservableProperty] public partial string? Description { get; set; }
	[ObservableProperty] public partial string? Hints { get; set; }
	#endregion

	[ObservableProperty] public required partial IEnumerable<CategoryModel> Categories { get; set; }
	[ObservableProperty] public partial ObservableCollection<string>? Units { get; set; }

	public RecipeCreateVM(IRecipeRepo recipeRepo) {
		_recipeRepo = recipeRepo;
		InitAsync().ConfigureAwait(false);
	}
	private async Task InitAsync() {
		Categories = await _recipeRepo.GetCategories();
	}

	[RelayCommand]
	private async Task AddIngredient() =>
		Ingredients.Add(new());
	[RelayCommand]
	private async Task RemoveIngredient(IngredientModel ingredient) =>
		Ingredients.Remove(ingredient);
	[RelayCommand]
	private async Task AddSpice() =>
		Spices.Add(new());
	[RelayCommand]
	private async Task RemoveSpice(IngredientModel ingredient) =>
		Spices.Remove(ingredient);
	[RelayCommand]
	private async Task CreateRecipe() {
		RecipeModel recipe = new() {
			Name = Name,
			Category = Category,
			Ingredients = Ingredients,
			Spices = Spices,
			Description = Description,
			Hints = Hints
		};
		await _recipeRepo.AddRecipe(recipe);
		await Shell.Current.GoToAsync("..");
	}
	[RelayCommand]
	private async Task DiscardRecipe() {
		
		await Shell.Current.GoToAsync("..");
	}
}