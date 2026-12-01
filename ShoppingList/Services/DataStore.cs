using System.Text.Json;
using ShoppingList.Models;

namespace ShoppingList.Services;

public static class DataStore
{
    public static string[] Units = { "szt.", "kg", "g", "l", "ml", "op." };
    public static string[] Stores = { "Biedronka", "Lidl", "Selgros", "Kaufland", "Auchan", "Żabka" };

    public static string OtherCategory = "Inne";

    static string filePath = Path.Combine(FileSystem.AppDataDirectory, "lista_zakupow.json");

    public static AppData Data = new AppData();

    public static void Load()
    {
        try
        {
            if (File.Exists(filePath))
            {
                string json = File.ReadAllText(filePath);
                AppData loaded = JsonSerializer.Deserialize<AppData>(json);
                if (loaded != null)
                {
                    Data = loaded;
                    FixData();
                    return;
                }
            }
        }
        catch (Exception)
        {
            
        }

        CreateStarterData();
        Save();
    }

    public static void Save()
    {
        JsonSerializerOptions options = new JsonSerializerOptions();
        options.WriteIndented = true;
        string json = JsonSerializer.Serialize(Data, options);
        File.WriteAllText(filePath, json);
    }

    public static bool SameText(string a, string b)
    {
        if (a == null || b == null)
        {
            return false;
        }
        return a.Trim().ToLower() == b.Trim().ToLower();
    }

    public static Category FindCategory(string name)
    {
        foreach (Category category in Data.Categories)
        {
            if (SameText(category.Name, name))
            {
                return category;
            }
        }
        return null;
    }

    public static Category GetCategory(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            name = OtherCategory;
        }

        Category category = FindCategory(name);
        if (category == null)
        {
            category = new Category();
            category.Name = name.Trim();
            Data.Categories.Add(category);
        }
        return category;
    }

    static void FixData()
    {
        if (Data.Categories == null)
        {
            Data.Categories = new List<Category>();
        }

        if (Data.Products == null)
        {
            Data.Products = new List<Product>();
        }

        if (Data.Recipes == null)
        {
            Data.Recipes = new List<Recipe>();
        }

        foreach (Product product in Data.Products)
        {
            FixProduct(product);
        }

        foreach (Recipe recipe in Data.Recipes)
        {
            if (string.IsNullOrWhiteSpace(recipe.Instructions))
            {
                recipe.Instructions = GetStarterInstructions(recipe.Name);
            }
        }
    }

    static string GetStarterInstructions(string recipeName)
    {
        if (SameText(recipeName, "Naleśniki z serem"))
        {
            return "1. Wymieszaj mąkę, mleko i jajka na gładkie ciasto bez grudek. Odstaw na 15 minut.\n"
                 + "2. Rozgrzej patelnię i posmaruj ją cienko olejem.\n"
                 + "3. Wlej cienką warstwę ciasta i smaż naleśnik z obu stron na złoty kolor.\n"
                 + "4. Ser biały rozgnieć widelcem, możesz go posłodzić do smaku.\n"
                 + "5. Posmaruj naleśniki serem, zwiń je i podawaj na ciepło.";
        }

        if (SameText(recipeName, "Spaghetti bolognese"))
        {
            return "1. Obierz cebulę i marchew. Cebulę drobno pokrój, a marchew zetrzyj na tarce.\n"
                 + "2. Na rozgrzanym oleju podsmaż cebulę, dodaj mięso mielone i smaż, aż zmieni kolor.\n"
                 + "3. Dodaj marchew i passatę, dopraw solą i pieprzem. Duś pod przykryciem około 20 minut.\n"
                 + "4. W tym czasie ugotuj makaron w osolonej wodzie zgodnie z opisem na opakowaniu.\n"
                 + "5. Odcedź makaron i podawaj z sosem.";
        }

        return "Brak opisu przygotowania.";
    }

    public static void FixProduct(Product product)
    {
        if (product.Name == null) product.Name = "";
        if (product.Store == null) product.Store = "";
        if (product.Unit == null) product.Unit = Units[0];

        Category category = GetCategory(product.CategoryName);
        product.CategoryName = category.Name;
    }

    static void CreateStarterData()
    {
        Data = new AppData();

        string[] categories = { "Nabiał", "Warzywa", "Owoce", "Pieczywo", "Mięso i ryby",
                                "Produkty sypkie", "Napoje", "Chemia domowa", "Elektronika", "AGD" };
        foreach (string name in categories)
        {
            Category category = new Category();
            category.Name = name;
            Data.Categories.Add(category);
        }

        Recipe pancakes = new Recipe();
        pancakes.Name = "Naleśniki z serem";
        pancakes.Ingredients.Add(NewIngredient("Mąka pszenna", 250, "g", "Produkty sypkie"));
        pancakes.Ingredients.Add(NewIngredient("Mleko", 0.5, "l", "Nabiał"));
        pancakes.Ingredients.Add(NewIngredient("Jajka", 3, "szt.", "Nabiał"));
        pancakes.Ingredients.Add(NewIngredient("Ser biały", 250, "g", "Nabiał"));
        pancakes.Instructions = GetStarterInstructions(pancakes.Name);
        Data.Recipes.Add(pancakes);

        Recipe spaghetti = new Recipe();
        spaghetti.Name = "Spaghetti bolognese";
        spaghetti.Ingredients.Add(NewIngredient("Makaron spaghetti", 400, "g", "Produkty sypkie"));
        spaghetti.Ingredients.Add(NewIngredient("Mięso mielone", 500, "g", "Mięso i ryby"));
        spaghetti.Ingredients.Add(NewIngredient("Passata pomidorowa", 1, "op.", "Produkty sypkie"));
        spaghetti.Ingredients.Add(NewIngredient("Cebula", 1, "szt.", "Warzywa"));
        spaghetti.Ingredients.Add(NewIngredient("Marchew", 2, "szt.", "Warzywa"));
        spaghetti.Instructions = GetStarterInstructions(spaghetti.Name);
        Data.Recipes.Add(spaghetti);
    }

    static Ingredient NewIngredient(string name, double quantity, string unit, string category)
    {
        Ingredient ingredient = new Ingredient();
        ingredient.Name = name;
        ingredient.Quantity = quantity;
        ingredient.Unit = unit;
        ingredient.Category = category;
        return ingredient;
    }
}
