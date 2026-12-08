namespace ShoppingList.Models;

public class ShoppingData
{
    public List<Category> Categories { get; set; } = new List<Category>();
    public List<Product> Products { get; set; } = new List<Product>();
    public List<Recipe> Recipes { get; set; } = new List<Recipe>();
}
