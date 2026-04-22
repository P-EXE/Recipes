using MyApp.ViewModels;

namespace MyApp.Views;

public partial class CategoriesPage : ContentPage {
	public CategoriesPage(CategoriesVM vm) {
		InitializeComponent();
		BindingContext = vm;
	}
}