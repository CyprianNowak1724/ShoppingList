using System.Globalization;
using ShoppingList.Models;
using ShoppingList.Services;

namespace ShoppingList.Controllers;

public static class ShoppingController
{
    public static void AddProduct(Product product)
    {
        DataStore.Data.Products.Add(product);
        DataStore.Save();
    }

    public static void RemoveProduct(Product product)
    {
        DataStore.Data.Products.Remove(product);
        DataStore.Save();
    }

    public static int RemoveProductsInCategory(Category category, bool onlyBought)
    {
        List<Product> toRemove = new List<Product>();
        foreach (Product product in DataStore.Data.Products)
        {
            if (!DataStore.SameText(product.CategoryName, category.Name))
            {
                continue;
            }
            if (onlyBought && !product.Bought)
            {
                continue;
            }
            toRemove.Add(product);
        }

        foreach (Product product in toRemove)
        {
            DataStore.Data.Products.Remove(product);
        }

        DataStore.Save();
        return toRemove.Count;
    }

    public static int CountInCategory(Category category, bool onlyBought)
    {
        int count = 0;
        foreach (Product product in DataStore.Data.Products)
        {
            if (DataStore.SameText(product.CategoryName, category.Name) && (!onlyBought || product.Bought))
            {
                count++;
            }
        }
        return count;
    }

    public static bool ChangeQuantity(Product product, double change)
    {
        double newQuantity = product.Quantity + change;
        if (newQuantity <= 0)
        {
            return false;
        }

        product.Quantity = newQuantity;
        DataStore.Save();
        return true;
    }

    public static bool SetQuantity(Product product, double quantity)
    {
        if (quantity <= 0 || !IsWholeNumberOk(product.Unit, quantity))
        {
            return false;
        }

        product.Quantity = quantity;
        DataStore.Save();
        return true;
    }

    public static bool IsWholeNumberOk(string unit, double quantity)
    {
        if (unit == "szt." || unit == "op.")
        {
            return quantity == Math.Floor(quantity);
        }
        return true;
    }

    public const string WholeNumberMessage = "Dla sztuk i opakowań wpisz liczbę całkowitą, np. 1, 2 lub 3.";

    public static void SetBought(Product product, bool bought)
    {
        product.Bought = bought;
        DataStore.Save();
    }

    public static bool AddCategory(string name)
    {
        if (string.IsNullOrWhiteSpace(name) || DataStore.FindCategory(name) != null)
        {
            return false;
        }

        Category category = new Category();
        category.Name = name.Trim();
        DataStore.Data.Categories.Add(category);
        DataStore.Save();
        return true;
    }

    public static void SetCategoryExpanded(Category category, bool expanded)
    {
        category.Expanded = expanded;
        DataStore.Save();
    }

    public static string GetToggleText(bool expanded)
    {
        if (expanded)
        {
            return "Zwiń";
        }
        return "Rozwiń";
    }

    public static int CountToBuy()
    {
        int count = 0;
        foreach (Product product in DataStore.Data.Products)
        {
            if (!product.Bought)
            {
                count++;
            }
        }
        return count;
    }

    public static List<CategoryGroup> GetCategoryGroups(string searchText)
    {
        bool searching = !string.IsNullOrWhiteSpace(searchText);
        List<CategoryGroup> groups = new List<CategoryGroup>();

        foreach (Category category in DataStore.Data.Categories)
        {
            CategoryGroup group = GetCategoryGroup(category, searchText);

            if (searching && group.IsEmpty)
            {
                continue;
            }

            groups.Add(group);
        }

        return groups;
    }

    public static CategoryGroup GetCategoryGroup(Category category, string searchText)
    {
        string search = "";
        if (searchText != null)
        {
            search = searchText.Trim().ToLower();
        }

        CategoryGroup group = new CategoryGroup();
        group.Category = category;
        group.Name = category.Name;

        int all = 0;
        int bought = 0;

        foreach (Product product in DataStore.Data.Products)
        {
            if (!DataStore.SameText(product.CategoryName, category.Name))
            {
                continue;
            }

            all++;
            if (product.Bought)
            {
                bought++;
            }
            else if (MatchesSearch(product, search))
            {
                group.Products.Add(product);
            }
        }

        foreach (Product product in DataStore.Data.Products)
        {
            if (DataStore.SameText(product.CategoryName, category.Name)
                && product.Bought && MatchesSearch(product, search))
            {
                group.Products.Add(product);
            }
        }

        group.Counter = "kupione " + bought + " z " + all;
        group.IsEmpty = group.Products.Count == 0;

        if (search != "")
        {
            group.Expanded = true;
        }
        else
        {
            group.Expanded = category.Expanded;
        }
        group.ToggleText = GetToggleText(group.Expanded);

        return group;
    }

    static bool MatchesSearch(Product product, string search)
    {
        if (search == "")
        {
            return true;
        }
        return product.Name.ToLower().Contains(search);
    }

    public static List<Product> GetShopList(string store, int sortType)
    {
        List<Product> list = new List<Product>();

        foreach (Product product in DataStore.Data.Products)
        {
            if (product.Bought)
            {
                continue;
            }

            if (store != "" && product.Store != store)
            {
                continue;
            }

            list.Add(product);
        }

        SortProducts(list, sortType);
        return list;
    }

    static void SortProducts(List<Product> list, int sortType)
    {
        for (int i = 0; i < list.Count - 1; i++)
        {
            for (int j = 0; j < list.Count - 1 - i; j++)
            {
                if (ShouldSwap(list[j], list[j + 1], sortType))
                {
                    Product temp = list[j];
                    list[j] = list[j + 1];
                    list[j + 1] = temp;
                }
            }
        }
    }

    static bool ShouldSwap(Product a, Product b, int sortType)
    {
        if (sortType == 1)
        {
            return CompareText(a.Name, b.Name) > 0;
        }

        if (sortType == 2)
        {
            return a.Quantity < b.Quantity;
        }

        int result = CompareText(a.CategoryName, b.CategoryName);
        if (result != 0)
        {
            return result > 0;
        }
        return CompareText(a.Name, b.Name) > 0;
    }

    static int CompareText(string a, string b)
    {
        return string.Compare(a, b, StringComparison.CurrentCultureIgnoreCase);
    }

    public static double ReadNumber(string text)
    {
        if (string.IsNullOrWhiteSpace(text))
        {
            return -1;
        }

        text = text.Trim().Replace(",", ".");
        double value;
        if (double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out value))
        {
            return value;
        }
        return -1;
    }
}
