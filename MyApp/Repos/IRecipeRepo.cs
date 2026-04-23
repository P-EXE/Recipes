using MyApp.Models;

namespace MyApp.Repos;

public interface IRecipeRepo {
	public Task AddRecipe(RecipeModel recipe);
	public Task<IEnumerable<RecipeModel>> GetRecipes();
	public Task<IEnumerable<RecipeModel>> GetRecipes(Func<string, RecipeModel> predicate);
	public Task RemoveRecipe(RecipeModel recipe);
	public Task<IEnumerable<CategoryModel>> GetCategories();
}