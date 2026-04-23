using MyApp.Models;

namespace MyApp.Repos;

public class RecipeRepoMock : IRecipeRepo {
	private ICollection<RecipeModel> Recipes { get; set; } = [];
	private ICollection<CategoryModel> Categories { get; set; } = [];

	public RecipeRepoMock() {
		Recipes = SeedRecipes();
		Categories = SeedCategories();
	}

	private ICollection<RecipeModel> SeedRecipes() {
		ICollection<RecipeModel> recipes = [];
		for (int i = 0; i <= 5; i++) {
			recipes.Add(new() {
				Name = $"Becherkuchen {i}",
				Category = new() {
					Name = "Category",
				},
				Ingredients = [
					new() {
						Name = "Ei",
						Amount = 3,
						Unit = "Stk."
					},
					new() {
						Name = "Kristallzucker",
						Amount = 1,
						Unit = "Becher"
					},
					new() {
						Name = "Vanillezucker",
						Amount = 1,
						Unit = "Pkg."
					},
					new() {
						Name = "Öl (kein Olivenöl !!!)",
						Amount = 0.5,
						Unit = "Becher"
					},
					new() {
						Name = "Sauerrahm",
						Amount = 1,
						Unit = "Becher"
					},
					new() {
						Name = "Kakao (grobkörnig)",
						Amount = 1,
						Unit = "Becher"
					},
					new() {
						Name = "geriebene Nüsse (Haselnüsse)",
						Amount = 1,
						Unit = "Becher"
					},
					new() {
						Name = "Mehl (glatt)",
						Amount = 1,
						Unit = "Becher"
					},
					new() {
						Name = "Backpulver",
						Amount = 0.75,
						Unit = "Pkg."
					},
				],
				Spices = [
					new() {
						Name = "Salz",
						Amount = 1,
						Unit = "Prise"
					},
				],
				Description =
					"1) Eier, Zucker, Vanillezucker und Salz schaumig rühren. Öl langsam einrühren, Sauerrahm, Kakao und Nüsse unter ständigem Rühren dazugeben. Danach Mehl mit Backpulver mischen und unterrühren.\n" +
					"Form mit Backpapier auskleiden, befetten und bemehlen.\n\n" +
					"2) Danach im vorgeheiztem Backrohr bei 160*C Heißluft ca. 45 Minuten backen.\n\n" +
					"3) Mit Backnadel testen —> saubere Backnadel heißt fertig.\n\n" +
					"4) Kuchen auf einen Teller stürzen, mit Marmelade bestreichen und die Schokoglasur darauf geben.",
				Hints = "Wenn kein Kakao verwendet wird -> 1,5 mal geriebene Nüsse"
			});
		}

		return recipes;
	}
	private ICollection<CategoryModel> SeedCategories() {
		return [
			new(name: "Suppen / Vorspeisen", imageSource: ImageSource.FromFile("ramen.jpg")),
			new(name: "Hauptspeisen", imageSource: ImageSource.FromFile("ramen.jpg")),
			new(name: "Nachspeisen / Süßspeisen", imageSource: ImageSource.FromFile("ramen.jpg")),
			new(name: "Saisonales / Geburtstage", imageSource: ImageSource.FromFile("ramen.jpg")),
			new(name: "Sonstiges (Dips/Saucen)", imageSource: ImageSource.FromFile("ramen.jpg")),
			new(name: "Teige (z.B. Brot, Pizza Gnocchi)", imageSource: ImageSource.FromFile("ramen.jpg"))
		];
	}

	public Task AddRecipe(RecipeModel recipe) {
		Recipes.Add(recipe);
		return Task.CompletedTask;
	}

	public Task<IEnumerable<RecipeModel>> GetRecipes() => Task.FromResult<IEnumerable<RecipeModel>>(Recipes);

	public Task<IEnumerable<RecipeModel>> GetRecipes(Func<string, RecipeModel> predicate) {
		throw new NotImplementedException();
	}
	public async Task RemoveRecipe(RecipeModel recipe) =>
		Recipes.Remove(recipe);

	public Task<IEnumerable<CategoryModel>> GetCategories() => Task.FromResult<IEnumerable<CategoryModel>>(Categories);
}