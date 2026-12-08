using ShoppingList.Models;
using ShoppingList.Services;

namespace ShoppingList.Controllers;

public static class CategoryController
{
    public static List<Category> Categories = new List<Category>();

    public static string OtherCategory = "Inne";

    public static void AddDefaultCategories()
    {
        string[] names = { "Nabiał", "Warzywa", "Owoce", "Pieczywo", "Mięso i ryby",
                           "Produkty sypkie", "Napoje", "Chemia domowa", "Elektronika", "AGD" };

        for (int i = 0; i < names.Length; i++)
        {
            Category category = new Category();
            category.Name = names[i];
            Categories.Add(category);
        }
    }

    public static bool Add(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            return false;
        }
        if (Find(name) != null)
        {
            return false;
        }

        Category category = new Category();
        category.Name = name.Trim();
        Categories.Add(category);
        StorageService.Save();
        return true;
    }

    public static Category Find(string name)
    {
        if (name == null)
        {
            return null;
        }

        foreach (Category category in Categories)
        {
            if (category.Name.ToLower() == name.Trim().ToLower())
            {
                return category;
            }
        }
        return null;
    }

    public static Category FindOrCreate(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            name = OtherCategory;
        }

        Category category = Find(name);
        if (category == null)
        {
            category = new Category();
            category.Name = name.Trim();
            Categories.Add(category);
            StorageService.Save();
        }
        return category;
    }

    public static void SetExpanded(Category category, bool expanded)
    {
        category.Expanded = expanded;
        StorageService.Save();
    }

    public static string GetToggleText(bool expanded)
    {
        if (expanded)
        {
            return "Zwiń";
        }
        return "Rozwiń";
    }

    public static List<Category> GetCategoriesToShow(string searchText)
    {
        List<Category> result = new List<Category>();

        foreach (Category category in Categories)
        {
            if (string.IsNullOrWhiteSpace(searchText))
            {
                result.Add(category);
            }
            else if (ProductController.GetProductsInCategory(category, searchText).Count > 0)
            {
                result.Add(category);
            }
        }

        return result;
    }
}
