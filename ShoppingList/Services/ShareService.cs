using System.Text.Json;
using ShoppingList.Models;
using Microsoft.Maui.ApplicationModel.DataTransfer;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Devices;

namespace ShoppingList.Services;

public static class ShareService
{
    public static async Task<string> Export()
    {
        AppData toSend = new AppData();
        toSend.Categories = DataStore.Data.Categories;
        toSend.Products = DataStore.Data.Products;
        toSend.Recipes = DataStore.Data.Recipes;

        JsonSerializerOptions options = new JsonSerializerOptions();
        options.WriteIndented = true;
        string json = JsonSerializer.Serialize(toSend, options);

        string fileName = "lista_zakupow_" + DateTime.Now.ToString("yyyy-MM-dd_HH-mm") + ".json";

        if (DeviceInfo.Platform == DevicePlatform.WinUI)
        {
            string downloads = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            Directory.CreateDirectory(downloads);

            string savePath = Path.Combine(downloads, fileName);
            File.WriteAllText(savePath, json);
            return savePath;
        }

        string path = Path.Combine(FileSystem.CacheDirectory, fileName);
        File.WriteAllText(path, json);

        ShareFileRequest request = new ShareFileRequest();
        request.Title = "Udostępnij listę zakupów";
        request.File = new ShareFile(path, "application/json");
        await Share.Default.RequestAsync(request);
        return "";
    }

    public static async Task<string> Import()
    {
        PickOptions options = new PickOptions();
        options.PickerTitle = "Wybierz plik z listą zakupów";

        FileResult file = await FilePicker.Default.PickAsync(options);
        if (file == null)
        {
            return "";
        }

        string json;
        using (Stream stream = await file.OpenReadAsync())
        {
            using (StreamReader reader = new StreamReader(stream))
            {
                json = await reader.ReadToEndAsync();
            }
        }

        AppData data = JsonSerializer.Deserialize<AppData>(json);

        if (data == null || (data.Products == null && data.Recipes == null))
        {
            throw new JsonException();
        }

        int productCount = 0;
        if (data.Products != null)
        {
            productCount = ImportProducts(data.Products);
        }

        int recipeCount = 0;
        if (data.Recipes != null)
        {
            recipeCount = ImportRecipes(data.Recipes);
        }

        DataStore.Save();
        return "Zaimportowano produktów: " + productCount + "\nZaimportowano przepisów: " + recipeCount;
    }

    static int ImportProducts(List<Product> products)
    {
        int count = 0;
        foreach (Product imported in products)
        {
            if (string.IsNullOrWhiteSpace(imported.Name) || imported.Quantity <= 0)
            {
                continue;
            }

            Product product = new Product();
            product.Name = imported.Name;
            product.Unit = imported.Unit;
            product.Quantity = imported.Quantity;
            product.Bought = imported.Bought;
            product.Optional = imported.Optional;
            product.Store = imported.Store;
            product.CategoryName = imported.CategoryName;
            DataStore.FixProduct(product);
            DataStore.Data.Products.Add(product);
            count++;
        }
        return count;
    }

    static int ImportRecipes(List<Recipe> recipes)
    {
        int count = 0;
        foreach (Recipe imported in recipes)
        {
            if (string.IsNullOrWhiteSpace(imported.Name) || RecipeExists(imported.Name))
            {
                continue;
            }

            Recipe recipe = new Recipe();
            recipe.Name = imported.Name.Trim();
            recipe.Instructions = imported.Instructions;
            if (string.IsNullOrWhiteSpace(recipe.Instructions))
            {
                recipe.Instructions = "Brak opisu przygotowania.";
            }

            if (imported.Ingredients != null)
            {
                foreach (Ingredient importedIngredient in imported.Ingredients)
                {
                    if (string.IsNullOrWhiteSpace(importedIngredient.Name) || importedIngredient.Quantity <= 0)
                    {
                        continue;
                    }

                    Ingredient ingredient = new Ingredient();
                    ingredient.Name = importedIngredient.Name;
                    ingredient.Quantity = importedIngredient.Quantity;
                    ingredient.Unit = importedIngredient.Unit;
                    if (ingredient.Unit == null)
                    {
                        ingredient.Unit = DataStore.Units[0];
                    }

                    ingredient.Category = DataStore.GetCategory(importedIngredient.Category).Name;
                    recipe.Ingredients.Add(ingredient);
                }
            }

            if (recipe.Ingredients.Count == 0)
            {
                continue;
            }

            DataStore.Data.Recipes.Add(recipe);
            count++;
        }
        return count;
    }

    static bool RecipeExists(string name)
    {
        foreach (Recipe recipe in DataStore.Data.Recipes)
        {
            if (DataStore.SameText(recipe.Name, name))
            {
                return true;
            }
        }
        return false;
    }
}
