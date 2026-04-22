namespace MyApp.Models;

public class RecipeModel {
  public required string Name { get; set; }
  public required CategoryModel Category { get; set; }
  public required IEnumerable<IngredientModel> Ingredients { get; set; } = [];
  public IEnumerable<IngredientModel>? Spices { get; set; } = [];
  public string? Description { get; set; }
  public string? Hints { get; set; }
  public string? ImagePath { get; set; }
}