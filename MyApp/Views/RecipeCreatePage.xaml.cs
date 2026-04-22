using MyApp.ViewModels;

namespace MyApp.Views;

public partial class RecipeCreatePage : ContentPage {
	public RecipeCreatePage(RecipeCreateVM vm) {
		InitializeComponent();
		BindingContext = vm;
	}
}