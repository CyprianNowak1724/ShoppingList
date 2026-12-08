using ShoppingList.Models;
using ShoppingList.Services;

namespace ShoppingList.Controllers;

public static class RecipeController
{
    public static List<Recipe> Recipes = new List<Recipe>();

    public static void Add(Recipe recipe)
    {
        Recipes.Add(recipe);
        StorageService.Save();
    }

    public static void Remove(Recipe recipe)
    {
        Recipes.Remove(recipe);
        StorageService.Save();
    }

    public static void AddIngredientsToList(Recipe recipe)
    {
        foreach (Ingredient ingredient in recipe.Ingredients)
        {
            Category category = CategoryController.FindOrCreate(ingredient.CategoryName);
            Product existing = FindProductToBuy(ingredient.Name, category.Name, ingredient.Unit);

            if (existing != null)
            {
                existing.Quantity = existing.Quantity + ingredient.Quantity;
            }
            else
            {
                Product product = new Product();
                product.Name = ingredient.Name;
                product.Quantity = ingredient.Quantity;
                product.Unit = ingredient.Unit;
                product.CategoryName = category.Name;
                ProductController.Products.Add(product);
            }
        }

        StorageService.Save();
    }

    static Product FindProductToBuy(string name, string categoryName, string unit)
    {
        foreach (Product product in ProductController.Products)
        {
            if (!product.Bought
                && product.Name.ToLower() == name.ToLower()
                && product.CategoryName == categoryName
                && product.Unit == unit)
            {
                return product;
            }
        }
        return null;
    }

    public static void AddDefaultRecipes()
    {
        Recipe pancakes = new Recipe();
        pancakes.Name = "Naleśniki z serem";
        pancakes.Ingredients.Add(NewIngredient("Mąka pszenna", 250, "g", "Produkty sypkie"));
        pancakes.Ingredients.Add(NewIngredient("Mleko", 0.5, "l", "Nabiał"));
        pancakes.Ingredients.Add(NewIngredient("Jajka", 3, "szt.", "Nabiał"));
        pancakes.Ingredients.Add(NewIngredient("Ser biały", 250, "g", "Nabiał"));
        pancakes.Instructions =
              "1. Wymieszaj mąkę, mleko i jajka na gładkie ciasto bez grudek. Odstaw na 15 minut.\n"
            + "2. Rozgrzej patelnię i posmaruj ją cienko olejem.\n"
            + "3. Wlej cienką warstwę ciasta i smaż naleśnik z obu stron na złoty kolor.\n"
            + "4. Ser biały rozgnieć widelcem, możesz go posłodzić do smaku.\n"
            + "5. Posmaruj naleśniki serem, zwiń je i podawaj na ciepło.";
        Recipes.Add(pancakes);

        Recipe spaghetti = new Recipe();
        spaghetti.Name = "Spaghetti bolognese";
        spaghetti.Ingredients.Add(NewIngredient("Makaron spaghetti", 400, "g", "Produkty sypkie"));
        spaghetti.Ingredients.Add(NewIngredient("Mięso mielone", 500, "g", "Mięso i ryby"));
        spaghetti.Ingredients.Add(NewIngredient("Passata pomidorowa", 1, "op.", "Produkty sypkie"));
        spaghetti.Ingredients.Add(NewIngredient("Cebula", 1, "szt.", "Warzywa"));
        spaghetti.Ingredients.Add(NewIngredient("Marchew", 2, "szt.", "Warzywa"));
        spaghetti.Instructions =
              "1. Obierz cebulę i marchew. Cebulę drobno pokrój, a marchew zetrzyj na tarce.\n"
            + "2. Na rozgrzanym oleju podsmaż cebulę, dodaj mięso mielone i smaż, aż zmieni kolor.\n"
            + "3. Dodaj marchew i passatę, dopraw solą i pieprzem. Duś pod przykryciem około 20 minut.\n"
            + "4. W tym czasie ugotuj makaron w osolonej wodzie zgodnie z opisem na opakowaniu.\n"
            + "5. Odcedź makaron i podawaj z sosem.";
        Recipes.Add(spaghetti);
    }

    static Ingredient NewIngredient(string name, double quantity, string unit, string category)
    {
        Ingredient ingredient = new Ingredient();
        ingredient.Name = name;
        ingredient.Quantity = quantity;
        ingredient.Unit = unit;
        ingredient.CategoryName = category;
        return ingredient;
    }
}
