using MyApp.ViewModels;

namespace MyApp.Views;

public partial class RecipeUpdatePage : ContentPage {
	public RecipeUpdatePage(RecipeUpdateVM vm) {
		InitializeComponent();
		BindingContext = vm;
	}
}