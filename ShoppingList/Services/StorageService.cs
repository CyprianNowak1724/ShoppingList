using System.Text.Json;
using CommunityToolkit.Maui.Storage;
using ShoppingList.Controllers;
using ShoppingList.Models;

namespace ShoppingList.Services;

public static class StorageService
{
    static string dataPath = Path.Combine(FileSystem.AppDataDirectory, "data.json");

    static string exportFileName = "lista-zakupow.json";
    
    public static void Save()
    {
        ShoppingData data = new ShoppingData();
        data.Categories = CategoryController.Categories;
        data.Products = ProductController.Products;
        data.Recipes = RecipeController.Recipes;

        string json = JsonSerializer.Serialize(data);
        File.WriteAllText(dataPath, json);
    }

    public static ShoppingData Load()
    {
        if (!File.Exists(dataPath))
        {
            return null;
        }

        try
        {
            string json = File.ReadAllText(dataPath);
            return JsonSerializer.Deserialize<ShoppingData>(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }
    
    public static async Task<bool> ExportProducts(List<Product> products)
    {
        FolderPickerResult result = await FolderPicker.Default.PickAsync();
        if (!result.IsSuccessful)
        {
            return false;
        }

        string path = Path.Combine(result.Folder.Path, exportFileName);
        string json = JsonSerializer.Serialize(products);

        try
        {
            File.WriteAllText(path, json);
            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
    
    public static async Task<List<Product>> ImportProducts()
    {
        FileResult file = await FilePicker.Default.PickAsync();
        if (file == null)
        {
            return null;
        }

        try
        {
            string json = File.ReadAllText(file.FullPath);
            return JsonSerializer.Deserialize<List<Product>>(json);
        }
        catch (Exception)
        {
            return null;
        }
    }
}
