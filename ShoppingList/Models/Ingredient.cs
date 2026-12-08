namespace ShoppingList.Models;

public class Ingredient
{
    public string Name { get; set; } = "";
    public double Quantity { get; set; } = 1;
    public string Unit { get; set; } = "szt.";

    public string CategoryName { get; set; } = "";
}
