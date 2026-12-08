namespace ShoppingList.Models;

public class Recipe
{
    public string Name { get; set; } = "";
    public List<Ingredient> Ingredients { get; set; } = new List<Ingredient>();

    public string Instructions { get; set; } = "";
}
