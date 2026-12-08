using System.Globalization;
using ShoppingList.Models;
using ShoppingList.Services;

namespace ShoppingList.Controllers;

public static class ProductController
{
    public static List<Product> Products = new List<Product>();

    public static string[] Units = { "szt.", "kg", "g", "l", "ml", "op." };

    public const int SortByCategory = 0;
    public const int SortByName = 1;
    public const int SortByQuantity = 2;

    public const string WholeNumberMessage = "Dla sztuk i opakowań wpisz liczbę całkowitą, np. 1, 2 lub 3.";
    
    public static void CheckCategories()
    {
        foreach (Product product in Products)
        {
            Category category = CategoryController.FindOrCreate(product.CategoryName);
            product.CategoryName = category.Name;
        }
    }

    public static async Task<bool> Export()
    {
        return await StorageService.ExportProducts(Products);
    }

    public static async Task<int> Import()
    {
        List<Product> imported = await StorageService.ImportProducts();
        if (imported == null)
        {
            return -1;
        }

        Products = imported;
        CheckCategories();
        StorageService.Save();
        return Products.Count;
    }

    public static void Add(Product product)
    {
        Products.Add(product);
        StorageService.Save();
    }

    public static void Remove(Product product)
    {
        Products.Remove(product);
        StorageService.Save();
    }

    public static void SetBought(Product product, bool bought)
    {
        product.Bought = bought;
        StorageService.Save();
    }

    public static bool ChangeQuantity(Product product, double change)
    {
        double newQuantity = product.Quantity + change;
        if (newQuantity <= 0)
        {
            return false;
        }

        product.Quantity = newQuantity;
        StorageService.Save();
        return true;
    }

    public static bool SetQuantity(Product product, double quantity)
    {
        if (quantity <= 0)
        {
            return false;
        }
        if (!IsWholeNumberOk(product.Unit, quantity))
        {
            return false;
        }

        product.Quantity = quantity;
        StorageService.Save();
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

    public static int CountToBuy()
    {
        int count = 0;
        foreach (Product product in Products)
        {
            if (!product.Bought)
            {
                count++;
            }
        }
        return count;
    }

    static bool MatchesSearch(Product product, string searchText)
    {
        if (string.IsNullOrWhiteSpace(searchText))
        {
            return true;
        }

        string name = product.Name.ToLower();
        string search = searchText.Trim().ToLower();
        return name.Contains(search);
    }

    public static List<Product> GetProductsInCategory(Category category, string searchText)
    {
        List<Product> notBought = new List<Product>();
        List<Product> bought = new List<Product>();

        foreach (Product product in Products)
        {
            if (product.CategoryName != category.Name)
            {
                continue;
            }
            if (!MatchesSearch(product, searchText))
            {
                continue;
            }

            if (product.Bought)
            {
                bought.Add(product);
            }
            else
            {
                notBought.Add(product);
            }
        }

        List<Product> result = new List<Product>();
        result.AddRange(notBought);
        result.AddRange(bought);
        return result;
    }

    public static int CountInCategory(Category category, bool onlyBought)
    {
        int count = 0;
        foreach (Product product in Products)
        {
            if (product.CategoryName != category.Name)
            {
                continue;
            }
            if (onlyBought && !product.Bought)
            {
                continue;
            }
            count++;
        }
        return count;
    }

    public static void RemoveFromCategory(Category category, bool onlyBought)
    {
        for (int i = Products.Count - 1; i >= 0; i--)
        {
            Product product = Products[i];

            if (product.CategoryName != category.Name)
            {
                continue;
            }
            if (onlyBought && !product.Bought)
            {
                continue;
            }

            Products.RemoveAt(i);
        }

        StorageService.Save();
    }

    public static List<Product> GetShopList(string store, int sortType)
    {
        List<Product> list = new List<Product>();

        foreach (Product product in Products)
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

        return list;
    }

    static bool ShouldSwap(Product first, Product second, int sortType)
    {
        switch (sortType)
        {
            case SortByName:
                return string.Compare(first.Name, second.Name, true) > 0;

            case SortByQuantity:
                return first.Quantity < second.Quantity;

            default:
                int compareCategory = string.Compare(first.CategoryName, second.CategoryName, true);
                if (compareCategory != 0)
                {
                    return compareCategory > 0;
                }
                return string.Compare(first.Name, second.Name, true) > 0;
        }
    }
}
