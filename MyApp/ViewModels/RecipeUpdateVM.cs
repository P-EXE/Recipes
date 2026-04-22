using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MyApp.Models;
using MyApp.Repos;

namespace MyApp.ViewModels;

[QueryProperty(nameof(Recipe), nameof(Recipe))]
public partial class RecipeUpdateVM : ObservableObject {
	[ObservableProperty] public partial RecipeModel? Recipe { get; set; }
}