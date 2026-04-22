using MyApp.Views;

namespace MyApp;

public static class Router {
  public static Task RegisterRoutes() {
	Routing.RegisterRoute($"{Routes.CategoriesPage}/{Routes.RecipesPage}", typeof(RecipesPage));
	Routing.RegisterRoute($"{Routes.CategoriesPage}/{Routes.RecipesPage}/{Routes.RecipeCreatePage}", typeof(RecipeCreatePage));
	Routing.RegisterRoute($"{Routes.CategoriesPage}/{Routes.RecipesPage}/{Routes.RecipeReadPage}", typeof(RecipeReadPage));
	Routing.RegisterRoute($"{Routes.CategoriesPage}/{Routes.RecipesPage}/{Routes.RecipeReadPage}/{Routes.RecipeUpdatePage}", typeof(RecipeUpdatePage));

	return Task.CompletedTask;
  }
}