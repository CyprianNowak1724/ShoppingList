namespace ShoppingList.Models;

public class CategoryGroup
{
    public Category Category { get; set; }
    public string Name { get; set; } = "";
    public bool Expanded { get; set; } = true;
    public string ToggleText { get; set; } = "";
    public string Counter { get; set; } = "";
    public bool IsEmpty { get; set; } = true;
    public List<Product> Products { get; set; } = new List<Product>();
}
