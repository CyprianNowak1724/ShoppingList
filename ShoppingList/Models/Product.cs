namespace ShoppingList.Models;

public class Product
{
    public string Name { get; set; } = "";
    public string Unit { get; set; } = "szt.";
    public double Quantity { get; set; } = 1;
    public bool Bought { get; set; } = false;
    public bool Optional { get; set; } = false;

    public string Store { get; set; } = "";

    public string CategoryName { get; set; } = "";
}
