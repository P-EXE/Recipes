using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyApp.ViewModels;

namespace MyApp.Views;

public partial class RecipesPage : ContentPage {
	public RecipesPage(RecipesVM vm) {
		InitializeComponent();
		BindingContext = vm;
	}
}